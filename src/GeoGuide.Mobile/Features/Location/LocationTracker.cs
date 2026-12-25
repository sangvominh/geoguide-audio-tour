using Android.Content;
using Android.Locations;
using Android.OS;
using AndroidLocation = Android.Locations.Location;

namespace GeoGuide.Mobile.Features.Location;

public enum TrackingState
{
    Stopped,
    Running,
    NeedsPermission,
    NeedsGps
}

public sealed record Position(double Latitude, double Longitude, double? AccuracyMeters);

/// <summary>
/// Follows the visitor's position while the app is on screen.
/// Uses Android directly: MAUI's Geolocation only reports after 50 m of movement, so it cannot tell that
/// a visitor is standing at a place.
/// </summary>
public sealed class LocationTracker : Java.Lang.Object, ILocationListener
{
    private const long IntervalMilliseconds = 3000;

    /// <summary>How long a satellite position is preferred over a less precise one from Wi-Fi and cell towers.</summary>
    private static readonly TimeSpan GpsLifetime = TimeSpan.FromSeconds(15);

    private readonly LocationManager _manager =
        (LocationManager)Android.App.Application.Context.GetSystemService(Context.LocationService)!;

    private DateTimeOffset _lastGpsAt = DateTimeOffset.MinValue;

    /// <summary>Raised on the main thread about every 3 seconds, also when the visitor stands still.</summary>
    public event EventHandler<Position>? Updated;

    public TrackingState State { get; private set; } = TrackingState.Stopped;

    /// <summary>Safe to call again, for example after the visitor changed a setting. Call from the main thread.</summary>
    public async Task StartAsync()
    {
        if (await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>() != PermissionStatus.Granted)
        {
            State = TrackingState.NeedsPermission;
            return;
        }

        _manager.RemoveUpdates(this);
        State = TrackingState.NeedsGps;

        foreach (var provider in (string[])[LocationManager.GpsProvider, LocationManager.NetworkProvider])
        {
            if (_manager.IsProviderEnabled(provider))
            {
                _manager.RequestLocationUpdates(provider, IntervalMilliseconds, 0, this, Looper.MainLooper);
                State = TrackingState.Running;
            }
        }
    }

    public void Stop()
    {
        _manager.RemoveUpdates(this);
        State = TrackingState.Stopped;
    }

    public static async Task<bool> RequestPermissionAsync() =>
        await Permissions.RequestAsync<Permissions.LocationWhenInUse>() == PermissionStatus.Granted;

    public void OnLocationChanged(AndroidLocation location)
    {
        var now = DateTimeOffset.UtcNow;
        if (location.Provider == LocationManager.GpsProvider)
        {
            _lastGpsAt = now;
        }
        else if (now - _lastGpsAt < GpsLifetime)
        {
            return;
        }

        Updated?.Invoke(this, new Position(
            location.Latitude,
            location.Longitude,
            location.HasAccuracy ? location.Accuracy : null));
    }

    // Older Android versions call these; the state is checked again whenever the app comes back on screen.
    public void OnProviderDisabled(string provider)
    {
    }

    public void OnProviderEnabled(string provider)
    {
    }

    public void OnStatusChanged(string? provider, Availability status, Bundle? extras)
    {
    }
}
