using GeoGuide.Mobile.Features.Stamps;
using GeoGuide.Mobile.Features.Sync;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Narration;

/// <summary>Tells one story at a time: plays the recording if there is one, otherwise the phone reads the script.</summary>
public sealed class NarrationPlayer(PlaybackLogQueue logs, StampBook stamps, AutoPlayRule autoPlay, PhoneVoice voice)
{
    private CancellationTokenSource? _cancellation;
    private Task _playback = Task.CompletedTask;
    private bool _isSaying;
    private IReadOnlyList<string> _missingVoices = [];

    /// <summary>Raised on the main thread when anything but Sentence changes.</summary>
    public event EventHandler? Changed;

    /// <summary>Raised on the main thread when the next sentence starts.</summary>
    public event EventHandler? SentenceChanged;

    /// <summary>The place whose story is being told; null when it is quiet.</summary>
    public PoiDto? Current { get; private set; }

    /// <summary>The story being told, counted from 0 in the stories of Current.</summary>
    public int StoryIndex { get; private set; }

    /// <summary>The sentence being read, counted from 0; null when the voice does not tell or a recording is played.</summary>
    public int? Sentence { get; private set; }

    /// <summary>The story to offer after the last one was heard to the end; null when there is none.</summary>
    public (PoiDto Poi, int StoryIndex)? Next { get; private set; }

    /// <summary>Whether a place or a short message is being read.</summary>
    public bool IsAudible => Current is not null || _isSaying;

    public string? Error { get; private set; }

    /// <summary>A language some places need but the phone cannot read; null when there is none.</summary>
    public string? MissingVoice => _missingVoices.FirstOrDefault();

    /// <summary>Looks for the voices these places need. The visitor may install one at any time.</summary>
    public async Task CheckVoicesAsync(IEnumerable<PoiDto> pois)
    {
        var languages = pois
            .SelectMany(StoriesOf)
            .Where(NeedsVoice)
            .GroupBy(story => story.LanguageCode)
            .OrderByDescending(group => group.Key == AppSettings.Language)
            .Select(group => group.Key)
            .ToList();

        var missing = new List<string>();
        foreach (var language in languages)
        {
            if (!await voice.CanReadAsync(language))
            {
                missing.Add(language);
            }
        }

        if (!missing.SequenceEqual(_missingVoices))
        {
            _missingVoices = missing;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>False while the phone lacks the voice this place needs.</summary>
    public bool CanPlay(PoiDto poi) =>
        StoriesOf(poi).All(story => !NeedsVoice(story) || !_missingVoices.Contains(story.LanguageCode));

    /// <summary>
    /// Stops what is playing and tells a story of this place. Call from the main thread.
    /// A place that starts by itself tells one story and offers the next; a visitor who asked for it hears them all.
    /// </summary>
    /// <param name="storyIndex">Null for the first story the visitor has not heard yet.</param>
    /// <param name="onlyOne">Tell one story, also to a visitor who asked for it.</param>
    /// <returns>True when what was asked for was told to the end.</returns>
    public async Task<bool> PlayAsync(PoiDto poi, string triggerType, int? storyIndex = null, bool onlyOne = false)
    {
        autoPlay.MarkPlayed(poi.Id, DateTimeOffset.UtcNow);
        _cancellation?.Cancel();
        var cancellation = _cancellation = new CancellationTokenSource();

        // Wait for the previous narration to go silent; a newer call may take over meanwhile.
        await _playback;
        if (cancellation.IsCancellationRequested)
        {
            return false;
        }

        Console.WriteLine($"GeoGuide starts a place: {triggerType}");
        var narration = RunAsync(poi, triggerType, storyIndex, onlyOne, cancellation.Token);
        _playback = narration;
        return await narration;
    }

    /// <summary>
    /// Reads a short message, such as the way to the next stop. It never interrupts a place, gives way when one starts,
    /// replaces an earlier message and does not count as a listen. Call from the main thread.
    /// </summary>
    /// <returns>True when the message was read to the end.</returns>
    public async Task<bool> SayAsync(string text, string languageCode)
    {
        if (Current is not null)
        {
            return false;
        }

        _cancellation?.Cancel();
        var cancellation = _cancellation = new CancellationTokenSource();
        await _playback;
        if (cancellation.IsCancellationRequested)
        {
            return false;
        }

        var message = SayNowAsync(text, languageCode, cancellation.Token);
        _playback = message;
        return await message;
    }

    private async Task<bool> SayNowAsync(string text, string languageCode, CancellationToken cancellationToken)
    {
        SetSaying(true);
        try
        {
            var wasRead = await voice.ReadAsync(text, languageCode, cancellationToken);
            Console.WriteLine(wasRead ? $"GeoGuide said: {text}" : $"GeoGuide has no voice for: {text}");
            return wasRead;
        }
        catch (System.OperationCanceledException)
        {
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GeoGuide message failed: {ex}");
            return false;
        }
        finally
        {
            SetSaying(false);
        }
    }

    public void Stop() => _cancellation?.Cancel();

    /// <summary>Stops offering the next story, because the visitor has walked on.</summary>
    public void ForgetNext()
    {
        if (Next is not null)
        {
            Next = null;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    private async Task<bool> RunAsync(PoiDto poi, string triggerType, int? storyIndex, bool onlyOne, CancellationToken cancellationToken)
    {
        var stories = StoriesOf(poi);
        string? error = null;
        var wasTold = false;
        (PoiDto, int)? next = null;
        SetState(poi, Math.Clamp(storyIndex ?? 0, 0, stories.Count - 1), null, null);

        try
        {
            var onSite = stamps.IsOnSite(poi, triggerType);
            var index = storyIndex ?? await FirstUnheardAsync(stories);
            var isLogged = false;

            for (; index < stories.Count; index++)
            {
                SetState(poi, index, null, null);
                var startedAt = DateTimeOffset.UtcNow;
                error = await ReadAloudAsync(stories[index], cancellationToken);
                if (error is not null || cancellationToken.IsCancellationRequested)
                {
                    break;
                }

                // Several stories in a row are one visit to the place.
                if (!isLogged)
                {
                    isLogged = true;
                    await logs.AddAsync(poi.Id, triggerType, startedAt);
                    _ = logs.SendPendingAsync();
                }

                await stamps.AddListenAsync(poi, stories[index].Id, onSite);
                if (triggerType == TriggerTypes.Gps)
                {
                    next = index + 1 < stories.Count ? (poi, index + 1) : null;
                    break;
                }

                if (onlyOne)
                {
                    break;
                }
            }

            wasTold = error is null && !cancellationToken.IsCancellationRequested;
        }
        catch (System.OperationCanceledException)
        {
            // The visitor pressed stop or chose another place.
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GeoGuide narration failed: {ex}");
            error = AppText.ReadError;
        }

        SetState(null, 0, next, error);
        return wasTold;
    }

    private async Task<int> FirstUnheardAsync(IReadOnlyList<Story> stories)
    {
        var heard = await stamps.GetHeardStoriesAsync();
        for (var i = 0; i < stories.Count; i++)
        {
            if (!heard.Contains(stories[i].Id))
            {
                return i;
            }
        }

        return 0;
    }

    /// <returns>A message for the visitor when the phone has no voice for the language.</returns>
    private async Task<string?> ReadAloudAsync(Story story, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(story.AudioUrl))
        {
            try
            {
                await AudioPlayer.PlayAsync(story.AudioUrl, cancellationToken);
                return null;
            }
            catch (Exception ex) when (ex is not System.OperationCanceledException)
            {
                // Offline or a broken link: read the script instead.
                Console.WriteLine($"GeoGuide recording failed: {ex.Message}");
            }
        }

        void OnSentence(int sentence) => MainThread.BeginInvokeOnMainThread(() =>
        {
            // A report can arrive after the visitor has stopped this story.
            if (!cancellationToken.IsCancellationRequested)
            {
                Sentence = sentence;
                SentenceChanged?.Invoke(this, EventArgs.Empty);
            }
        });

        return await voice.ReadAsync(story.Script, story.LanguageCode, cancellationToken, OnSentence)
            ? null
            : AppText.NoVoice(story.LanguageCode);
    }

    private static IReadOnlyList<Story> StoriesOf(PoiDto poi) => Story.Of(poi, AppSettings.Language ?? Languages.Vietnamese);

    private static bool NeedsVoice(Story story) => string.IsNullOrWhiteSpace(story.AudioUrl);

    private void SetSaying(bool isSaying)
    {
        _isSaying = isSaying;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void SetState(PoiDto? current, int storyIndex, (PoiDto, int)? next, string? error)
    {
        Current = current;
        StoryIndex = storyIndex;
        Sentence = null;
        Next = next;
        Error = error;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
