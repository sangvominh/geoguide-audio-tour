using AVFoundation;
using GeoGuide.Mobile.Features.Narration;

namespace GeoGuide.Mobile;

/// <summary>
/// Makes narration audible with the silent switch on and the phone locked, and lowers the visitor's music meanwhile.
/// </summary>
public static class NarrationSound
{
    public static void Attach(NarrationPlayer player)
    {
        var session = AVAudioSession.SharedInstance();

        // Sound that mixes with other apps is also the only kind that iOS lets a hidden app start.
        Log(session.SetCategory(AVAudioSessionCategory.Playback, AVAudioSessionCategoryOptions.DuckOthers));

        player.Changed += (_, _) =>
        {
            if (player.Current is not null)
            {
                Log(session.SetActive(true));
            }
            else
            {
                Log(session.SetActive(false, AVAudioSessionSetActiveOptions.NotifyOthersOnDeactivation));
            }
        };
    }

    private static void Log(Foundation.NSError? error)
    {
        if (error is not null)
        {
            Console.WriteLine($"GeoGuide sound failed: {error.LocalizedDescription}");
        }
    }
}
