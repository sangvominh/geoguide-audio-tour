using GeoGuide.Mobile.Features.Sync;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Narration;

/// <summary>Plays one narration at a time: the recording if there is one, otherwise the phone reads the script.</summary>
public sealed class NarrationPlayer(PlaybackLogQueue logs)
{
    private CancellationTokenSource? _cancellation;
    private Task _playback = Task.CompletedTask;

    /// <summary>Raised on the main thread when Current or Error changes.</summary>
    public event EventHandler? Changed;

    public PoiDto? Current { get; private set; }

    public string? Error { get; private set; }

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

    public void Stop() => _cancellation?.Cancel();

    private async Task RunAsync(PoiDto poi, string triggerType, CancellationToken cancellationToken)
    {
        SetState(poi, null);
        string? error = null;

        try
        {
            var startedAt = DateTimeOffset.UtcNow;
            error = await ReadAloudAsync(Shared.Narration.For(poi, AppSettings.Language ?? Languages.Vietnamese), cancellationToken);
            if (error is null && !cancellationToken.IsCancellationRequested)
            {
                await logs.AddAsync(poi.Id, triggerType, startedAt);
                _ = logs.SendPendingAsync();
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
    private static async Task<string?> ReadAloudAsync(Shared.Narration narration, CancellationToken cancellationToken)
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

        var voices = await TextToSpeech.Default.GetLocalesAsync();
        var voice = voices.FirstOrDefault(v => Languages.Normalize(v.Language) == narration.LanguageCode);
        if (voice is null)
        {
            return AppText.NoVoice(narration.LanguageCode);
        }

        await TextToSpeech.Default.SpeakAsync(narration.Text, new SpeechOptions { Locale = voice }, cancellationToken);
        return null;
    }

    private void SetState(PoiDto? current, string? error)
    {
        Current = current;
        Error = error;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
