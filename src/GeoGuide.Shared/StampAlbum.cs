namespace GeoGuide.Shared;

/// <summary>A stamp the visitor has earned. The name is kept, so the stamp outlives a place that is taken off the server.</summary>
/// <param name="OnSite">The visitor was at the place, instead of listening from somewhere else.</param>
public sealed record Stamp(Guid PoiId, string Name, DateTimeOffset EarnedAt, bool OnSite);

/// <summary>
/// The stamps of one visitor. Hearing a place to the end earns its stamp, once.
/// A stamp earned from afar is stamped again when the visitor hears the place while standing there.
/// </summary>
public sealed class StampAlbum(IEnumerable<Stamp> earned)
{
    private readonly Dictionary<Guid, Stamp> _stamps = earned.ToDictionary(stamp => stamp.PoiId);

    public IReadOnlyCollection<Stamp> Stamps => _stamps.Values;

    public Stamp? Find(Guid poiId) => _stamps.GetValueOrDefault(poiId);

    /// <summary>Call when a place was heard to the end. Returns the stamp if it is new or was stamped again, else null.</summary>
    public Stamp? AddListen(PoiDto poi, bool onSite, DateTimeOffset now)
    {
        if (Find(poi.Id) is { } existing && (existing.OnSite || !onSite))
        {
            return null;
        }

        return _stamps[poi.Id] = new Stamp(poi.Id, poi.Name, now, onSite);
    }
}
