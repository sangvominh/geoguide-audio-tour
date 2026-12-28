using Android.Content;
using Android.OS;
using Android.Speech.Tts;
using GeoGuide.Shared;
using AndroidTextToSpeech = Android.Speech.Tts.TextToSpeech;

namespace GeoGuide.Mobile.Features.Narration;

/// <summary>
/// Reads text aloud with the voices installed on the phone.
/// Uses Android directly: MAUI's TextToSpeech also lists voices that are not downloaded yet, and reports
/// a narration as finished when the phone in fact failed to read it.
/// </summary>
public sealed class PhoneVoice
{
    private const string GoogleEngine = "com.google.android.tts";

    private static readonly TimeSpan EngineTimeout = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan SpeechStartTimeout = TimeSpan.FromSeconds(20);

    private readonly Dictionary<string, Engine> _engines = [];
    private readonly SemaphoreSlim _enginesLock = new(1);

    /// <summary>Whether the phone can read this language right now.</summary>
    public async Task<bool> CanReadAsync(string languageCode) => await FindAsync(languageCode) is not null;

    /// <param name="onSentence">Told the number of each sentence of the text when it starts, on any thread.</param>
    /// <returns>False when the phone has no voice for the language.</returns>
    /// <exception cref="InvalidOperationException">The phone has a voice but failed to read the text.</exception>
    public async Task<bool> ReadAsync(string text, string languageCode, CancellationToken cancellationToken, Action<int>? onSentence = null)
    {
        if (await FindAsync(languageCode) is not var (engine, voice))
        {
            return false;
        }

        cancellationToken.ThrowIfCancellationRequested();
        Console.WriteLine($"GeoGuide reads {languageCode} with {engine.Name}, voice {voice.Name}");

        // Android tells when it starts a part, but not every voice tells where in the part it is.
        // The phone also refuses a text that is too long, so a very long sentence becomes several parts.
        var parts = Sentences.Split(text)
            .SelectMany((sentence, number) => SplitText(sentence, AndroidTextToSpeech.MaxSpeechInputLength).Select(part => (part, number)))
            .ToList();
        var speech = new Speech
        {
            LastPart = (parts.Count - 1).ToString(),
            PartStarted = part => onSentence?.Invoke(parts[part].number)
        };
        engine.Speech.SetOnUtteranceProgressListener(speech);
        if (engine.Speech.SetVoice(voice) != OperationResult.Success)
        {
            throw Failed(engine, $"voice {voice.Name} was refused");
        }

        try
        {
            for (var i = 0; i < parts.Count; i++)
            {
                var mode = i == 0 ? QueueMode.Flush : QueueMode.Add;
                if (engine.Speech.Speak(parts[i].part, mode, null, i.ToString()) != OperationResult.Success)
                {
                    throw Failed(engine, "the text was refused");
                }
            }

            await speech.Started.Task.WaitAsync(SpeechStartTimeout, cancellationToken);
            await speech.Finished.Task.WaitAsync(cancellationToken);
        }
        finally
        {
            engine.Speech.Stop();
        }

        return true;
    }

    /// <summary>Opens the phone's screen for downloading a voice.</summary>
    public async Task OpenDownloadAsync(string languageCode)
    {
        // An app that offers the voice can download it; otherwise Google's app, free on Google Play, has it.
        var engines = await GetEnginesAsync();
        var engine = engines.FirstOrDefault(e => VoicesFor(e, languageCode).Any());

        Intent[] screens =
        [
            engine is null
                ? new Intent(Intent.ActionView, Android.Net.Uri.Parse($"market://details?id={GoogleEngine}"))
                : new Intent(AndroidTextToSpeech.Engine.ActionInstallTtsData).SetPackage(engine.Name)!,
            new Intent("com.android.settings.TTS_SETTINGS"),
            new Intent(Android.Provider.Settings.ActionSettings)
        ];

        foreach (var screen in screens)
        {
            try
            {
                Android.App.Application.Context.StartActivity(screen.AddFlags(ActivityFlags.NewTask));
                return;
            }
            catch (Exception ex) when (ex is ActivityNotFoundException or Java.Lang.SecurityException)
            {
                Console.WriteLine($"GeoGuide cannot open {screen.Action}: {ex.Message}");
            }
        }
    }

    /// <summary>Prefers a voice that works without internet, then the phone's default speech app.</summary>
    private async Task<(Engine Engine, Voice Voice)?> FindAsync(string languageCode)
    {
        var isOnline = Connectivity.Current.NetworkAccess == NetworkAccess.Internet;

        return (await GetEnginesAsync())
            .SelectMany(engine => VoicesFor(engine, languageCode).Select(voice => (Engine: engine, Voice: voice)))
            .Where(found => IsDownloaded(found.Voice) && (isOnline || !found.Voice.IsNetworkConnectionRequired))
            .OrderBy(found => found.Voice.IsNetworkConnectionRequired)
            .ThenBy(found => found.Engine.Order)
            .ThenByDescending(found => (int)found.Voice.Quality)
            .ThenBy(found => found.Voice.Name, StringComparer.Ordinal)
            .Select(found => ((Engine, Voice)?)found)
            .FirstOrDefault();
    }

    private static bool IsDownloaded(Voice voice) =>
        voice.Features?.Contains(AndroidTextToSpeech.Engine.KeyFeatureNotInstalled) != true;

    private static IEnumerable<Voice> VoicesFor(Engine engine, string languageCode)
    {
        try
        {
            // Some speech apps write Vietnamese as "vie" instead of "vi"; the three-letter code matches both.
            var language = new Java.Util.Locale(languageCode).ISO3Language;
            return (engine.Speech.Voices ?? []).Where(voice => ThreeLetterCode(voice.Locale) == language).ToList();
        }
        catch (Java.Lang.Exception ex)
        {
            Console.WriteLine($"GeoGuide cannot list the voices of {engine.Name}: {ex.Message}");
            return [];
        }
    }

    private static string? ThreeLetterCode(Java.Util.Locale? locale)
    {
        try
        {
            return locale?.ISO3Language;
        }
        catch (Java.Util.MissingResourceException)
        {
            return null;
        }
    }

    // ----- Speech apps on the phone -----

    /// <summary>All working speech apps, the phone's default first. Also finds one installed a moment ago.</summary>
    private async Task<List<Engine>> GetEnginesAsync()
    {
        await _enginesLock.WaitAsync();
        try
        {
            // The first one is opened without a name, which gives the default one.
            var first = _engines.Values.FirstOrDefault() ?? await OpenAsync(null);
            if (first is null)
            {
                return [];
            }

            foreach (var info in first.Speech.Engines ?? [])
            {
                if (info.Name is { } name && !_engines.ContainsKey(name))
                {
                    await OpenAsync(name);
                }
            }

            return _engines.Values.OrderBy(engine => engine.Order).ToList();
        }
        finally
        {
            _enginesLock.Release();
        }
    }

    private async Task<Engine?> OpenAsync(string? name)
    {
        var ready = new ReadyListener();
        var speech = name is null
            ? new AndroidTextToSpeech(Android.App.Application.Context, ready)
            : new AndroidTextToSpeech(Android.App.Application.Context, ready, name);

        var opened = false;
        try
        {
            opened = await ready.Result.Task.WaitAsync(EngineTimeout);
        }
        catch (TimeoutException)
        {
            // Treated like a speech app that does not work.
        }

        name ??= speech.DefaultEngine;
        if (!opened || name is null)
        {
            Console.WriteLine($"GeoGuide cannot open the speech app {name}");
            speech.Shutdown();
            return null;
        }

        return _engines[name] = new Engine(name, speech, _engines.Count);
    }

    /// <summary>Closes the speech app, so the next narration opens it afresh.</summary>
    private InvalidOperationException Failed(Engine engine, string reason)
    {
        _engines.Remove(engine.Name);
        engine.Speech.Shutdown();
        return new InvalidOperationException($"{engine.Name}: {reason}");
    }

    private static List<string> SplitText(string text, int maxLength)
    {
        var parts = new List<string>();
        while (text.Length > maxLength)
        {
            var end = text.LastIndexOfAny(['.', '!', '?', '\n'], maxLength - 1) + 1;
            if (end == 0)
            {
                end = text.LastIndexOf(' ', maxLength - 1) + 1;
            }

            end = end == 0 ? maxLength : end;
            parts.Add(text[..end]);
            text = text[end..];
        }

        parts.Add(text);
        return parts;
    }

    private sealed record Engine(string Name, AndroidTextToSpeech Speech, int Order);

    private sealed class ReadyListener : Java.Lang.Object, AndroidTextToSpeech.IOnInitListener
    {
        public TaskCompletionSource<bool> Result { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public void OnInit(OperationResult status) => Result.TrySetResult(status == OperationResult.Success);
    }

    /// <summary>Follows one narration from its first part to its last.</summary>
    private sealed class Speech : UtteranceProgressListener
    {
        public required string LastPart { get; init; }

        public required Action<int> PartStarted { get; init; }

        public TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public TaskCompletionSource Finished { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public override void OnStart(string? utteranceId)
        {
            Started.TrySetResult();
            if (int.TryParse(utteranceId, out var part))
            {
                PartStarted(part);
            }
        }

        public override void OnDone(string? utteranceId)
        {
            Started.TrySetResult();
            if (utteranceId == LastPart)
            {
                Finished.TrySetResult();
            }
        }

        [Obsolete("Android calls the overload with an error code; this one is still abstract.")]
        public override void OnError(string? utteranceId) => Fail("unknown error");

        public override void OnError(string? utteranceId, TextToSpeechError errorCode) => Fail(errorCode.ToString());

        private void Fail(string reason)
        {
            Finished.TrySetException(new InvalidOperationException($"The phone could not read the text: {reason}"));
            Started.TrySetResult();
        }
    }
}
