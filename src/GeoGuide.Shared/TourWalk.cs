namespace GeoGuide.Shared;

/// <summary>
/// One visitor's progress along a tour. A stop is done once the visitor has heard or skipped it.
/// Stops can be heard in any order; the next one is always the first that is not done.
/// </summary>
public sealed class TourWalk
{
    private readonly HashSet<Guid> _done;

    /// <param name="pois">All places the app knows. A stop that is not among them is left out.</param>
    /// <param name="done">Stops done before the app was closed.</param>
    public TourWalk(TourDto tour, IEnumerable<PoiDto> pois, IEnumerable<Guid>? done = null)
    {
        Tour = tour;
        Stops = StopsOf(tour, pois);
        _done = [.. done ?? []];
    }

    public TourDto Tour { get; }

    /// <summary>In walking order.</summary>
    public IReadOnlyList<PoiDto> Stops { get; }

    public IReadOnlyCollection<Guid> Done => _done;

    /// <summary>Null when the tour is finished.</summary>
    public PoiDto? Next => Stops.FirstOrDefault(stop => !_done.Contains(stop.Id));

    /// <summary>1 for the first stop.</summary>
    public int NumberOf(PoiDto stop) => Stops.TakeWhile(s => s.Id != stop.Id).Count() + 1;

    /// <returns>False when the place is not a stop of this tour or was already done.</returns>
    public bool MarkDone(Guid poiId) => Stops.Any(stop => stop.Id == poiId) && _done.Add(poiId);

    public static IReadOnlyList<PoiDto> StopsOf(TourDto tour, IEnumerable<PoiDto> pois)
    {
        var byId = pois.ToDictionary(poi => poi.Id);
        return tour.PoiIds.Where(byId.ContainsKey).Select(id => byId[id]).ToList();
    }

    /// <summary>Length from stop to stop: along the streets where they are known, otherwise in a straight line.</summary>
    public static double LengthMeters(IReadOnlyList<PoiDto> stops, StreetMap? streets = null) => stops
        .Zip(stops.Skip(1), (from, to) => streets?.Walk(from.Latitude, from.Longitude, to.Latitude, to.Longitude) is { Count: > 1 } walk
            ? new WalkRoute(walk).Length
            : GeoDistance.Meters(from.Latitude, from.Longitude, to.Latitude, to.Longitude))
        .Sum();
}
