using System.Runtime.CompilerServices;
using System.Text.Json;
using GeoGuide.Shared;

namespace GeoGuide.Tests;

/// <summary>The places shipped with the app, for a first start without a network.</summary>
public class SavedPlacesTests
{
    [Fact]
    public void Every_place_and_story_is_in_the_file_once()
    {
        var pois = JsonSerializer.Deserialize<List<PoiDto>>(File.ReadAllText(PathOfFile()), JsonSerializerOptions.Web)!;

        Assert.NotEmpty(pois);
        Assert.Equal(pois.Count, pois.DistinctBy(poi => poi.Id).Count());
        Assert.All(pois, poi => Assert.False(string.IsNullOrWhiteSpace(Story.Of(poi, "vi")[0].Script)));
        Assert.Equal(pois.Sum(poi => poi.Stories.Count), pois.SelectMany(poi => poi.Stories).DistinctBy(story => story.Id).Count());
    }

    private static string PathOfFile([CallerFilePath] string thisFile = "") =>
        Path.Combine(Path.GetDirectoryName(thisFile)!, "../../src/GeoGuide.Mobile/Resources/Raw/poi-fallback.json");
}
