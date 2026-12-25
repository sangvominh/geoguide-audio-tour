using GeoGuide.Shared;

namespace GeoGuide.Tests;

public class TourWalkTests
{
    private static readonly PoiDto A = Place("A", 10.7700);
    private static readonly PoiDto B = Place("B", 10.7710);
    private static readonly PoiDto C = Place("C", 10.7720);
    private static readonly PoiDto[] Pois = [C, A, B];
    private static readonly TourDto Tour = new() { Id = Guid.NewGuid(), Name = "Tour", PoiIds = [A.Id, B.Id, C.Id] };

    [Fact]
    public void Leads_from_stop_to_stop_in_the_order_of_the_tour()
    {
        var walk = new TourWalk(Tour, Pois);

        Assert.Equal([A, B, C], walk.Stops);
        Assert.Equal(A, walk.Next);
        Assert.True(walk.MarkDone(A.Id));
        Assert.Equal(B, walk.Next);
        Assert.Equal(2, walk.NumberOf(B));
    }

    [Fact]
    public void A_stop_heard_early_is_not_asked_for_again()
    {
        var walk = new TourWalk(Tour, Pois);

        walk.MarkDone(B.Id);
        Assert.Equal(A, walk.Next);
        walk.MarkDone(A.Id);
        Assert.Equal(C, walk.Next);
        walk.MarkDone(C.Id);
        Assert.Null(walk.Next);
    }

    [Fact]
    public void Continues_after_the_app_was_closed()
    {
        var walk = new TourWalk(Tour, Pois);
        walk.MarkDone(A.Id);

        Assert.Equal(B, new TourWalk(Tour, Pois, walk.Done).Next);
    }

    [Fact]
    public void Leaves_out_a_place_that_is_no_longer_published()
    {
        var walk = new TourWalk(Tour, [A, C]);

        Assert.Equal([A, C], walk.Stops);
        Assert.Equal(2, walk.NumberOf(C));
    }

    [Fact]
    public void Another_place_does_not_change_the_progress()
    {
        var walk = new TourWalk(Tour, Pois);

        Assert.False(walk.MarkDone(Guid.NewGuid()));
        Assert.Empty(walk.Done);
    }

    [Fact]
    public void Measures_the_walk_from_stop_to_stop()
    {
        Assert.InRange(TourWalk.LengthMeters([A, B, C]), 220, 225);
        Assert.Equal(0, TourWalk.LengthMeters([A]));
    }

    private static PoiDto Place(string name, double latitude) =>
        new() { Id = Guid.NewGuid(), Name = name, Latitude = latitude, Longitude = 106.7 };
}
