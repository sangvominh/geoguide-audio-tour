using CoreLocation;
using Foundation;

namespace GeoGuide.Mobile.Features.Location;

/// <summary>
/// Follows the visitor's position, also while the phone is locked, as long as tracking started with the app on screen.
/// iOS then shows its blue location indicator, and "while using the app" is enough permission.
/// </summary>
public sealed class LocationTracker
{
    private static readonly TimeSpan ReportInterval = TimeSpan.FromSeconds(3);

    /// <summary>iOS may stay silent while the visitor stands still, so the last position stays valid for a while.</summary>
    private static readonly TimeSpan PositionLifetime = TimeSpan.FromSeconds(60);

    private readonly CLLocationManager _manager = new()
    {
        DesiredAccuracy = CLLocation.AccuracyBest,
        DistanceFilter = CLLocationDistance.FilterNone,
        ActivityType = CLActivityType.Fitness,
        PausesLocationUpdatesAutomatically = false,
        AllowsBackgroundLocationUpdates = true
    };

    private NSTimer? _timer;
    private CLLocation? _latest;

    public LocationTracker()
    {
        _manager.LocationsUpdated += (_, e) => _latest = e.Locations.LastOrDefault();
        // Without a handler iOS reports nothing; a temporary failure is followed by new positions.
        _manager.Failed += (_, e) => Console.WriteLine($"GeoGuide location failed: {e.Error?.LocalizedDescription}");
    }

    /// <summary>Whether positions keep coming after the visitor locks the phone.</summary>
    public static bool WorksWhenHidden => true;

    /// <summary>Raised on the main thread about every 3 seconds, also when the visitor stands still.</summary>
    public event EventHandler<Position>? Updated;

    public TrackingState State { get; private set; } = TrackingState.Stopped;

    /// <summary>Safe to call again, for example after the visitor changed a setting. Call from the main thread.</summary>
    public async Task StartAsync()
    {
        // This call can block, so iOS warns against making it on the main thread.
        var isLocationOn = await Task.Run(() => CLLocationManager.LocationServicesEnabled);
        Stop();

        if (!isLocationOn)
        {
            State = TrackingState.NeedsGps;
            return;
        }

        if (_manager.AuthorizationStatus is not (CLAuthorizationStatus.AuthorizedWhenInUse or CLAuthorizationStatus.AuthorizedAlways))
        {
            State = TrackingState.NeedsPermission;
            return;
        }

        _manager.StartUpdatingLocation();
        _timer = NSTimer.CreateRepeatingScheduledTimer(ReportInterval, _ => Report());
        State = TrackingState.Running;
    }

    public void Stop()
    {
        _timer?.Invalidate();
        _timer = null;
        _manager.StopUpdatingLocation();
        State = TrackingState.Stopped;
    }

    public static async Task<bool> RequestPermissionAsync() =>
        await Permissions.RequestAsync<Permissions.LocationWhenInUse>() == PermissionStatus.Granted;

    private void Report()
    {
        // A negative accuracy marks an invalid position.
        if (_latest is not { HorizontalAccuracy: >= 0 } location
            || -location.Timestamp.SecondsSinceNow > PositionLifetime.TotalSeconds)
        {
            return;
        }

        Updated?.Invoke(this, new Position(
            location.Coordinate.Latitude,
            location.Coordinate.Longitude,
            location.HorizontalAccuracy));
    }
}
