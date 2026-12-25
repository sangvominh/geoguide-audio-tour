namespace GeoGuide.Mobile.Features.Location;

public enum TrackingState
{
    Stopped,
    Running,
    NeedsPermission,
    NeedsGps
}

/// <summary>Follows the visitor's position while the app is on screen.</summary>
public sealed class LocationTracker
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(3);

    public event EventHandler<Microsoft.Maui.Devices.Sensors.Location>? Moved;

    public TrackingState State { get; private set; } = TrackingState.Stopped;

    public LocationTracker()
    {
        Geolocation.Default.LocationChanged += (_, e) => Moved?.Invoke(this, e.Location);
    }

    public async Task StartAsync()
    {
        if (Geolocation.Default.IsListeningForeground)
        {
            return;
        }

        if (await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>() != PermissionStatus.Granted)
        {
            State = TrackingState.NeedsPermission;
            return;
        }

        try
        {
            await Geolocation.Default.StartListeningForegroundAsync(
                new GeolocationListeningRequest(GeolocationAccuracy.Best, Interval));
            State = TrackingState.Running;
        }
        catch (FeatureNotEnabledException)
        {
            State = TrackingState.NeedsGps;
        }
    }

    public void Stop()
    {
        if (Geolocation.Default.IsListeningForeground)
        {
            Geolocation.Default.StopListeningForeground();
        }

        State = TrackingState.Stopped;
    }

    public static async Task<bool> RequestPermissionAsync() =>
        await Permissions.RequestAsync<Permissions.LocationWhenInUse>() == PermissionStatus.Granted;
}
