using System.Runtime.CompilerServices;
using System.Text.Json;
using GeoGuide.Shared;

namespace GeoGuide.Tests;

/// <summary>The places inside the app, which it shows before it has reached the server for the first time.</summary>
public class ShippedPlacesTests
{
    [Fact]
    public void Every_place_is_there_once()
    {
        var pois = JsonSerializer.Deserialize<List<PoiDto>>(File.ReadAllText(ShippedFile()), JsonSerializerOptions.Web)!;

        Assert.NotEmpty(pois);
        Assert.Equal(pois.Count, pois.DistinctBy(poi => poi.Id).Count());
        Assert.Equal(pois.Count, pois.DistinctBy(poi => poi.Name).Count());
    }

    private static string ShippedFile([CallerFilePath] string thisFile = "") =>
        Path.Combine(Path.GetDirectoryName(thisFile)!, "../../src/GeoGuide.Mobile/Resources/Raw/poi-fallback.json");
}
