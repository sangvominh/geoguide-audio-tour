using AVFoundation;
using Foundation;
using GeoGuide.Shared;
using UIKit;

namespace GeoGuide.Mobile.Features.Narration;

/// <summary>
/// Reads text aloud with the voices installed on the phone.
/// Uses iOS directly to pick the best voice and to notice when the phone does not start reading.
/// </summary>
public sealed class PhoneVoice
{
    private static readonly TimeSpan SpeechStartTimeout = TimeSpan.FromSeconds(20);

    /// <summary>Whether the phone can read this language right now.</summary>
    public Task<bool> CanReadAsync(string languageCode) => Task.FromResult(Find(languageCode) is not null);

    /// <param name="onSentence">Told the number of each sentence of the text when it starts, on any thread.</param>
    /// <returns>False when the phone has no voice for the language.</returns>
    /// <exception cref="TimeoutException">The phone has a voice but did not start reading.</exception>
    public async Task<bool> ReadAsync(string text, string languageCode, CancellationToken cancellationToken, Action<int>? onSentence = null)
    {
        if (Find(languageCode) is not { } voice)
        {
            return false;
        }

        try
        {
            await SpeakAsync(text, voice, onSentence, cancellationToken);
        }
        catch (TimeoutException)
        {
            // iOS reads in a separate process, which can get stuck while the app is hidden. Asking again starts it afresh.
            await SpeakAsync(text, voice, onSentence, cancellationToken);
        }

        return true;
    }

    private static async Task SpeakAsync(string text, AVSpeechSynthesisVoice voice, Action<int>? onSentence, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Console.WriteLine($"GeoGuide reads {voice.Language} with voice {voice.Identifier}");

        using var synthesizer = new AVSpeechSynthesizer();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var finished = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var utterance = new AVSpeechUtterance(text) { Voice = voice };

        void OnStarted(object? sender, AVSpeechSynthesizerUteranceEventArgs e) => started.TrySetResult();
        void OnFinished(object? sender, AVSpeechSynthesizerUteranceEventArgs e) => finished.TrySetResult();

        // iOS tells the position of every word. The sentence is the last one that starts at or before it.
        var sentenceStarts = new List<int> { 0 };
        foreach (var sentence in Sentences.Split(text))
        {
            sentenceStarts.Add(sentenceStarts[^1] + sentence.Length);
        }

        var current = -1;
        void OnWord(object? sender, AVSpeechSynthesizerWillSpeakEventArgs e)
        {
            var number = sentenceStarts.FindLastIndex(sentenceStarts.Count - 2, start => start <= (int)e.CharacterRange.Location);
            if (number != current)
            {
                current = number;
                onSentence?.Invoke(number);
            }
        }

        synthesizer.DidStartSpeechUtterance += OnStarted;
        synthesizer.DidFinishSpeechUtterance += OnFinished;
        synthesizer.WillSpeakRangeOfSpeechString += OnWord;
        try
        {
            synthesizer.SpeakUtterance(utterance);
            await started.Task.WaitAsync(SpeechStartTimeout, cancellationToken);
            Console.WriteLine("GeoGuide started reading");
            await finished.Task.WaitAsync(cancellationToken);
        }
        finally
        {
            synthesizer.DidStartSpeechUtterance -= OnStarted;
            synthesizer.DidFinishSpeechUtterance -= OnFinished;
            synthesizer.WillSpeakRangeOfSpeechString -= OnWord;
            synthesizer.StopSpeaking(AVSpeechBoundary.Immediate);
        }
    }

    /// <summary>Opens the Settings app; iOS does not let an app open the page with voices itself.</summary>
    public async Task OpenDownloadAsync(string languageCode) =>
        await UIApplication.SharedApplication.OpenUrlAsync(
            new NSUrl(UIApplication.OpenSettingsUrlString), new UIApplicationOpenUrlOptions());

    private static AVSpeechSynthesisVoice? Find(string languageCode) =>
        AVSpeechSynthesisVoice.GetSpeechVoices()
            .Where(voice => Languages.Normalize(voice.Language) == languageCode)
            .OrderByDescending(voice => (long)voice.Quality)
            // Without a better voice, take the phone's usual one instead of the first in the list, which can be a novelty voice.
            .ThenByDescending(voice => voice.Identifier == AVSpeechSynthesisVoice.FromLanguage(voice.Language)?.Identifier)
            .FirstOrDefault();
}
