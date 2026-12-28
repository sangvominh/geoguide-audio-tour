using GeoGuide.Shared;

namespace GeoGuide.Tests;

public class StampAlbumTests
{
    private static readonly PoiDto Market = new() { Id = Guid.NewGuid(), Name = "Chợ" };
    private static readonly DateTimeOffset Noon = DateTimeOffset.Parse("2026-12-28T12:00:00+07:00");

    [Fact]
    public void Hearing_a_place_earns_its_stamp_once()
    {
        var album = new StampAlbum([]);

        Assert.Equal(new Stamp(Market.Id, "Chợ", Noon, true), album.AddListen(Market, onSite: true, Noon));
        Assert.Null(album.AddListen(Market, onSite: true, Noon.AddHours(1)));
        Assert.Equal(Noon, album.Find(Market.Id)?.EarnedAt);
    }

    [Fact]
    public void A_stamp_from_afar_is_stamped_again_at_the_place_but_not_the_other_way_round()
    {
        var album = new StampAlbum([]);

        Assert.False(album.AddListen(Market, onSite: false, Noon)?.OnSite);
        Assert.Null(album.AddListen(Market, onSite: false, Noon.AddHours(1)));
        Assert.True(album.AddListen(Market, onSite: true, Noon.AddHours(2))?.OnSite);
        Assert.Null(album.AddListen(Market, onSite: false, Noon.AddHours(3)));
        Assert.True(Assert.Single(album.Stamps).OnSite);
    }

    [Fact]
    public void Saved_stamps_are_not_earned_again()
    {
        var album = new StampAlbum([new Stamp(Market.Id, "Chợ", Noon, true)]);

        Assert.Null(album.AddListen(Market, onSite: true, Noon.AddDays(1)));
    }
}
