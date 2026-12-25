using AVFoundation;
using Foundation;

namespace GeoGuide.Mobile.Features.Narration;

/// <summary>Streams a recording from the internet.</summary>
public static class AudioPlayer
{
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(15);

    public static async Task PlayAsync(string url, CancellationToken cancellationToken)
    {
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var finished = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        using var item = new AVPlayerItem(NSUrl.FromString(url) ?? throw new InvalidOperationException($"Not a link: {url}"));
        using var player = new AVPlayer(item);

        void Fail(NSError? error)
        {
            var exception = new InvalidOperationException($"Cannot play {url}: {error?.LocalizedDescription}");
            ready.TrySetException(exception);
            finished.TrySetException(exception);
        }

        using var status = item.AddObserver("status", NSKeyValueObservingOptions.Initial | NSKeyValueObservingOptions.New, _ =>
        {
            if (item.Status == AVPlayerItemStatus.ReadyToPlay)
            {
                ready.TrySetResult();
            }
            else if (item.Status == AVPlayerItemStatus.Failed)
            {
                Fail(item.Error);
            }
        });
        using var end = AVPlayerItem.Notifications.ObserveDidPlayToEndTime(item, (_, _) => finished.TrySetResult());
        using var broken = AVPlayerItem.Notifications.ObserveItemFailedToPlayToEndTime(item, (_, e) => Fail(e.Error));

        try
        {
            await ready.Task.WaitAsync(LoadTimeout, cancellationToken);
            player.Play();
            await finished.Task.WaitAsync(cancellationToken);
        }
        finally
        {
            player.Pause();
        }
    }
}
