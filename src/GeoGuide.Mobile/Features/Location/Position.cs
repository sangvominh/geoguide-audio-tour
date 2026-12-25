namespace GeoGuide.Mobile.Features.Location;

// The LocationTracker that produces these is in Platforms, once for Android and once for iPhone.

public enum TrackingState
{
    Stopped,
    Running,
    NeedsPermission,
    NeedsGps
}

public sealed record Position(double Latitude, double Longitude, double? AccuracyMeters);
