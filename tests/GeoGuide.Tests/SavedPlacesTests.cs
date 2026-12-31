using System.Runtime.CompilerServices;
using System.Text.Json;
using GeoGuide.Cms.Data.Seed;
using GeoGuide.Shared;

namespace GeoGuide.Tests;

/// <summary>The places and tours shipped with the app, for a first start without a network.</summary>
public class SavedPlacesTests
{
    [Fact]
    public void Every_place_and_story_is_in_the_file_once()
    {
        var pois = Read<PoiDto>("poi-fallback.json");

        Assert.NotEmpty(pois);
        Assert.Equal(pois.Count, pois.DistinctBy(poi => poi.Id).Count());
        Assert.All(pois, poi => Assert.False(string.IsNullOrWhiteSpace(Story.Of(poi, "vi")[0].Script)));
        Assert.Equal(pois.Sum(poi => poi.Stories.Count), pois.SelectMany(poi => poi.Stories).DistinctBy(story => story.Id).Count());
    }

    [Fact]
    public void The_tours_are_those_of_the_server_and_have_all_their_stops()
    {
        var pois = Read<PoiDto>("poi-fallback.json").Select(poi => poi.Id).ToHashSet();
        var tours = Read<TourDto>("tour-fallback.json").ToDictionary(tour => tour.Id);

        Assert.Equal(TourSeedData.Tours.OrderBy(tour => tour.CreatedAt).Select(tour => tour.Id), Read<TourDto>("tour-fallback.json").Select(tour => tour.Id));
        Assert.All(TourSeedData.Tours, seed =>
        {
            Assert.Equal(seed.Name, tours[seed.Id].Name);
            Assert.Equal(seed.Description, tours[seed.Id].Description);

            // The server leaves out places that are hidden.
            Assert.Equal(
                TourSeedData.TourPoiMappings
                    .Where(stop => stop.TourId == seed.Id && pois.Contains(stop.PoiId))
                    .OrderBy(stop => stop.OrderIndex)
                    .Select(stop => stop.PoiId),
                tours[seed.Id].PoiIds);
        });
    }

    internal static IReadOnlyList<PoiDto> ShippedPlaces() => Read<PoiDto>("poi-fallback.json");

    internal static IReadOnlyList<TourDto> ShippedTours() => Read<TourDto>("tour-fallback.json");

    private static List<T> Read<T>(string name, [CallerFilePath] string thisFile = "") =>
        JsonSerializer.Deserialize<List<T>>(
            File.ReadAllText(Path.Combine(Path.GetDirectoryName(thisFile)!, "../../src/GeoGuide.Mobile/Resources/Raw", name)),
            JsonSerializerOptions.Web)!;
}
