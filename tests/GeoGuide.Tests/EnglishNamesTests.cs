using GeoGuide.Cms.Data.Seed;
using GeoGuide.Shared;

namespace GeoGuide.Tests;

public class EnglishNamesTests
{
    [Fact]
    public void Every_name_belongs_to_a_place_or_a_tour()
    {
        var places = PoiSeedData.All.Select(poi => poi.Id).ToHashSet();
        Assert.All(EnglishNames.PlaceIds, id => Assert.Contains(id, places));
        var tours = SavedPlacesTests.ShippedTours().Select(tour => tour.Id).Order();
        Assert.Equal(tours, EnglishNames.TourIds.Order());
    }

    [Fact]
    public void Every_place_with_stories_has_an_English_name()
    {
        // Eating places keep the name on their sign.
        var missing = SavedPlacesTests.ShippedPlaces().Where(poi => poi.Stories.Count > 0 && !EnglishNames.PlaceIds.Contains(poi.Id));
        Assert.Empty(missing.Select(poi => poi.Name));
    }

    [Fact]
    public void A_place_keeps_its_Vietnamese_name_beside_the_English_one()
    {
        var market = new PoiDto { Id = Guid.Parse("9f0bbf75-a9fc-4a94-93a1-7c5ef0fc6a01"), Name = "Chợ Bến Thành" };
        var english = EnglishNames.Of(market);
        Assert.Equal(("Ben Thanh Market", "Chợ Bến Thành"), (english.Name, english.LocalName));
    }

    [Fact]
    public void A_place_without_an_English_name_stays_as_it_is()
    {
        var shop = new PoiDto { Id = Guid.NewGuid(), Name = "Ốc Vũ" };
        Assert.Same(shop, EnglishNames.Of(shop));
    }
}

public class PlaceSearchTests
{
    [Theory]
    [InlineData("duc ba", true)]
    [InlineData("ĐỨC", true)]
    [InlineData("cathedral", true)]
    [InlineData("  nha  tho ", true)]
    [InlineData("", true)]
    [InlineData("ben thanh", false)]
    public void Finds_a_place_without_accents_and_in_both_languages(string typed, bool found) =>
        Assert.Equal(found, PlaceSearch.Matches(typed, "Notre-Dame Cathedral", "Nhà thờ Đức Bà", null));
}
