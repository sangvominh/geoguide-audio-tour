using GeoGuide.Shared;

namespace GeoGuide.Cms.Data.Seed;

/// <summary>
/// Writes down where the seeded texts and positions come from. Positions come from OpenStreetMap, which allows storing
/// them with this credit. Google's terms do not allow storing positions from Google Maps.
/// </summary>
public static class SourceSeedData
{
    private static readonly DateOnly ReadOn = new(2026, 12, 28);

    public static SourceDto Page(string name, string title, string url) =>
        new() { Name = name, Title = title, Url = url, AccessedOn = ReadOn };

    public static SourceDto Wikipedia(string title, string page) =>
        Page("Wikipedia (CC BY-SA 4.0)", title, $"https://en.wikipedia.org/wiki/{page}");

    /// <param name="element">Such as "way/39514793".</param>
    public static SourceDto Map(string element) => new()
    {
        Name = "OpenStreetMap",
        Title = "© OpenStreetMap contributors (ODbL)",
        Url = $"https://www.openstreetmap.org/{element}",
        AccessedOn = ReadOn,
        Use = SourceUses.Location
    };
}
