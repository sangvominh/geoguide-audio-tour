using GeoGuide.Mobile.Features.Stamps;
using GeoGuide.Mobile.Features.Sync;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Narration;

/// <summary>Plays one narration at a time: the recording if there is one, otherwise the phone reads the script.</summary>
public sealed class NarrationPlayer(PlaybackLogQueue logs, StampBook stamps, PhoneVoice voice)
{
    private CancellationTokenSource? _cancellation;
    private Task _playback = Task.CompletedTask;
    private bool _isSaying;
    private IReadOnlyList<string> _missingVoices = [];

    /// <summary>Raised on the main thread when Current, IsAudible, Error or MissingVoice changes.</summary>
    public event EventHandler? Changed;

    public PoiDto? Current { get; private set; }

    /// <summary>Whether a place or a short message is being read.</summary>
    public bool IsAudible => Current is not null || _isSaying;

    public string? Error { get; private set; }

    /// <summary>A language some places need but the phone cannot read; null when there is none.</summary>
    public string? MissingVoice => _missingVoices.FirstOrDefault();

    /// <summary>Looks for the voices these places need. The visitor may install one at any time.</summary>
    public async Task CheckVoicesAsync(IEnumerable<PoiDto> pois)
    {
        var languages = pois
            .Select(NarrationFor)
            .Where(NeedsVoice)
            .GroupBy(narration => narration.LanguageCode)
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
    public bool CanPlay(PoiDto poi)
    {
        var narration = NarrationFor(poi);
        return !NeedsVoice(narration) || !_missingVoices.Contains(narration.LanguageCode);
    }

    /// <summary>Stops what is playing and starts this place. Call from the main thread.</summary>
    public async Task PlayAsync(PoiDto poi, string triggerType)
    {
        _cancellation?.Cancel();
        var cancellation = _cancellation = new CancellationTokenSource();

        // Wait for the previous narration to go silent; a newer call may take over meanwhile.
        await _playback;
        if (!cancellation.IsCancellationRequested)
        {
            await (_playback = RunAsync(poi, triggerType, cancellation.Token));
        }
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

    private async Task RunAsync(PoiDto poi, string triggerType, CancellationToken cancellationToken)
    {
        SetState(poi, null);
        string? error = null;

        try
        {
            var startedAt = DateTimeOffset.UtcNow;
            var onSite = stamps.IsOnSite(poi, triggerType);
            error = await ReadAloudAsync(NarrationFor(poi), cancellationToken);
            if (error is null && !cancellationToken.IsCancellationRequested)
            {
                await logs.AddAsync(poi.Id, triggerType, startedAt);
                _ = logs.SendPendingAsync();
                await stamps.AddListenAsync(poi, onSite);
            }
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

        SetState(null, error);
    }

    /// <returns>A message for the visitor when the phone has no voice for the language.</returns>
    private async Task<string?> ReadAloudAsync(Shared.Narration narration, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(narration.AudioUrl))
        {
            try
            {
                await AudioPlayer.PlayAsync(narration.AudioUrl, cancellationToken);
                return null;
            }
            catch (Exception ex) when (ex is not System.OperationCanceledException)
            {
                // Offline or a broken link: read the script instead.
                Console.WriteLine($"GeoGuide recording failed: {ex.Message}");
            }
        }

        return await voice.ReadAsync(narration.Text, narration.LanguageCode, cancellationToken)
            ? null
            : AppText.NoVoice(narration.LanguageCode);
    }

    private static Shared.Narration NarrationFor(PoiDto poi) =>
        Shared.Narration.For(poi, AppSettings.Language ?? Languages.Vietnamese);

    private static bool NeedsVoice(Shared.Narration narration) => string.IsNullOrWhiteSpace(narration.AudioUrl);

    private void SetSaying(bool isSaying)
    {
        _isSaying = isSaying;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void SetState(PoiDto? current, string? error)
    {
        Current = current;
        Error = error;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
