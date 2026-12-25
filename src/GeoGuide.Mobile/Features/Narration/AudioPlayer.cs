using Android.Media;

namespace GeoGuide.Mobile.Features.Narration;

/// <summary>Streams a recording from the internet.</summary>
public static class AudioPlayer
{
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(15);

    public static async Task PlayAsync(string url, CancellationToken cancellationToken)
    {
        var prepared = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var finished = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        using var player = new MediaPlayer();
        player.Prepared += (_, _) => prepared.TrySetResult();
        player.Completion += (_, _) => finished.TrySetResult();
        player.Error += (_, e) =>
        {
            var error = new InvalidOperationException($"Cannot play {url}: {e.What}");
            prepared.TrySetException(error);
            finished.TrySetException(error);
        };

        try
        {
            player.SetDataSource(url);
            player.PrepareAsync();
            await prepared.Task.WaitAsync(LoadTimeout, cancellationToken);
            player.Start();
            await finished.Task.WaitAsync(cancellationToken);
        }
        finally
        {
            player.Release();
        }
    }
}
