namespace GeoGuide.Shared;

/// <summary>
/// Decides when to start a narration by itself: the visitor has stayed inside a place's radius for a moment.
/// The place plays again only after the visitor has left it and its cooldown has passed.
/// </summary>
public sealed class AutoPlayRule
{
    /// <summary>Filters out someone passing by, and a single wrong GPS reading.</summary>
    public static readonly TimeSpan MinimumStay = TimeSpan.FromSeconds(8);

    /// <summary>A reading less accurate than this cannot tell which place the visitor is at.</summary>
    public const double WorstUsableAccuracyMeters = 100;

    /// <summary>A busy phone may fail to start its voice, and works a moment later.</summary>
    public const int MaximumAttempts = 4;

    private readonly Dictionary<Guid, DateTimeOffset> _enteredAt = [];
    private readonly Dictionary<Guid, DateTimeOffset> _playedAt = [];
    private readonly HashSet<Guid> _playedThisVisit = [];
    private readonly Dictionary<Guid, int> _failuresThisVisit = [];

    /// <summary>
    /// Call with every location reading. Returns the place to play now, or null.
    /// Visits to a place for which <paramref name="canPlay"/> is false are still tracked, but it is not chosen.
    /// </summary>
    /// <param name="arrivedAt">The stop of a tour the visitor was led to. It counts as reached even outside its radius:
    /// the street in front of a large building can be far from the middle of it.</param>
    public PoiDto? Update(
        IEnumerable<PoiDto> pois,
        double latitude,
        double longitude,
        double? accuracyMeters,
        DateTimeOffset now,
        Func<PoiDto, bool> canPlay,
        Guid? arrivedAt = null)
    {
        if (accuracyMeters > WorstUsableAccuracyMeters)
        {
            return null;
        }

        var ready = new List<(PoiDto Poi, double Distance)>();

        foreach (var poi in pois)
        {
            var distance = GeoDistance.Meters(latitude, longitude, poi.Latitude, poi.Longitude);
            if (distance > poi.TriggerRadiusMeters && poi.Id != arrivedAt)
            {
                _enteredAt.Remove(poi.Id);
                _playedThisVisit.Remove(poi.Id);
                _failuresThisVisit.Remove(poi.Id);
                continue;
            }

            _enteredAt.TryAdd(poi.Id, now);

            var stayedLongEnough = now - _enteredAt[poi.Id] >= MinimumStay;
            var coolingDown = _playedAt.TryGetValue(poi.Id, out var playedAt)
                && now - playedAt < TimeSpan.FromMinutes(poi.CooldownMinutes);

            if (stayedLongEnough && !coolingDown && !_playedThisVisit.Contains(poi.Id) && canPlay(poi))
            {
                ready.Add((poi, distance));
            }
        }

        if (ready.Count == 0)
        {
            return null;
        }

        var chosen = ready.OrderBy(r => r.Distance).ThenBy(r => r.Poi.Priority).First().Poi;
        MarkPlayed(chosen.Id, now);
        return chosen;
    }

    /// <summary>Also call this for a narration the visitor started, so it does not repeat by itself.</summary>
    public void MarkPlayed(Guid poiId, DateTimeOffset now)
    {
        _playedAt[poiId] = now;
        _playedThisVisit.Add(poiId);
    }

    /// <summary>The place could not be read aloud. It is tried again, but not forever.</summary>
    public void MarkFailed(Guid poiId)
    {
        var failures = _failuresThisVisit.GetValueOrDefault(poiId) + 1;
        _failuresThisVisit[poiId] = failures;
        if (failures < MaximumAttempts)
        {
            Forget([poiId]);
        }
    }

    /// <summary>Lets places play again at once, because the visitor starts a tour and expects to hear every stop.</summary>
    public void Forget(IEnumerable<Guid> poiIds)
    {
        foreach (var id in poiIds)
        {
            _playedAt.Remove(id);
            _playedThisVisit.Remove(id);
        }
    }
}
