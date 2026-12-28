namespace GeoGuide.Shared;

public enum TourCueKind
{
    /// <summary>Where the next stop is.</summary>
    Next,

    /// <summary>The visitor is almost there.</summary>
    Near,

    /// <summary>The visitor is walking away from the stop.</summary>
    Away,

    /// <summary>There is no next stop.</summary>
    Finished
}

/// <param name="Stop">For Finished, the last stop the visitor was sent to.</param>
/// <param name="Meters">Distance to the stop in a straight line.</param>
public sealed record TourCue(TourCueKind Kind, PoiDto Stop, double Meters, CompassDirection Direction);

/// <summary>
/// Decides when to tell a visitor on a tour where the next stop is, so that the phone can stay in the pocket.
/// </summary>
public sealed class TourDirections
{
    /// <summary>"Almost there" is said this far outside the radius in which the stop is read.</summary>
    public const double NearMeters = 100;

    /// <summary>Streets are not straight, so a short way in the wrong direction is normal.</summary>
    public const double AwayMeters = 120;

    private static readonly TimeSpan MinimumPause = TimeSpan.FromSeconds(60);

    private PoiDto? _stop;
    private double _closest;
    private bool _saidNear;
    private DateTimeOffset _saidAt;

    /// <summary>
    /// Call with every location reading while nothing is being read aloud. Returns what to say now, or null.
    /// </summary>
    /// <param name="next">The next stop; null when the tour is finished.</param>
    public TourCue? Update(PoiDto? next, double latitude, double longitude, double? accuracyMeters, DateTimeOffset now)
    {
        if (next is null)
        {
            var last = _stop;
            _stop = null;
            return last is null ? null : new TourCue(TourCueKind.Finished, last, 0, CompassDirection.North);
        }

        var meters = GeoDistance.Meters(latitude, longitude, next.Latitude, next.Longitude);

        // At the stop itself its introduction starts in a moment.
        if (accuracyMeters > AutoPlayRule.WorstUsableAccuracyMeters || meters <= next.TriggerRadiusMeters)
        {
            return null;
        }

        var isNear = meters <= next.TriggerRadiusMeters + NearMeters;

        if (_stop?.Id != next.Id)
        {
            _stop = next;
            _saidNear = isNear;
            return Say(TourCueKind.Next);
        }

        if (isNear && !_saidNear)
        {
            _saidNear = true;
            return Say(TourCueKind.Near);
        }

        _closest = Math.Min(_closest, meters);
        return meters - _closest > AwayMeters && now - _saidAt >= MinimumPause ? Say(TourCueKind.Away) : null;

        TourCue Say(TourCueKind kind)
        {
            _closest = meters;
            _saidAt = now;
            return new TourCue(kind, next, meters, Compass.Direction(latitude, longitude, next.Latitude, next.Longitude));
        }
    }

    /// <summary>Call when the visitor starts or ends a tour.</summary>
    public void Reset() => _stop = null;
}
