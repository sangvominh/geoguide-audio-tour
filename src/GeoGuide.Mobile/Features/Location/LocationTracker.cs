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

    /// <summary>Raised on the main thread when the visitor turns the phone's location on or off.</summary>
    public event EventHandler? StateChanged;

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

        // Also asks a source that is turned off, so that Android tells when the visitor turns it on.
        foreach (var provider in Providers)
        {
            _manager.RequestLocationUpdates(provider, IntervalMilliseconds, 0, this, Looper.MainLooper);
        }

        State = CheckProviders();
    }

    private IEnumerable<string> Providers =>
        ((string[])[LocationManager.GpsProvider, LocationManager.NetworkProvider]).Intersect(_manager.AllProviders);

    private TrackingState CheckProviders() =>
        Providers.Any(_manager.IsProviderEnabled) ? TrackingState.Running : TrackingState.NeedsGps;

    public void Stop()
    {
        _manager.RemoveUpdates(this);
        State = TrackingState.Stopped;
    }

    public static async Task<bool> RequestPermissionAsync() =>
        await Permissions.RequestAsync<Permissions.LocationWhenInUse>() == PermissionStatus.Granted;

    /// <summary>Opens the phone's screen with the switch for location.</summary>
    public static void OpenGpsSettings() => Android.App.Application.Context.StartActivity(
        new Intent(Android.Provider.Settings.ActionLocationSourceSettings).AddFlags(ActivityFlags.NewTask));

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

    public void OnProviderDisabled(string provider) => OnProvidersChanged();

    public void OnProviderEnabled(string provider) => OnProvidersChanged();

    private void OnProvidersChanged()
    {
        // Stopped and NeedsPermission stay as they are.
        if (State is TrackingState.Running or TrackingState.NeedsGps)
        {
            State = CheckProviders();
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    // Older Android versions call this.
    public void OnStatusChanged(string? provider, Availability status, Bundle? extras)
    {
    }
}
