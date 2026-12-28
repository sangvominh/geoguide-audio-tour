using GeoGuide.Shared;

namespace GeoGuide.Tests;

public class TourDirectionsTests
{
    private const double MetersPerDegree = 111_195;

    private readonly TourDirections _directions = new();
    private readonly PoiDto _stop = Stop();
    private DateTimeOffset _now = DateTimeOffset.Parse("2026-12-31T18:00:00+07:00");

    [Fact]
    public void Says_once_where_the_next_stop_is()
    {
        var cue = WalkTo(500);

        Assert.Equal(TourCueKind.Next, cue?.Kind);
        Assert.Equal(500, cue!.Meters, 1.0);
        Assert.Equal(CompassDirection.North, cue.Direction);
        Assert.Null(WalkTo(490));
    }

    [Fact]
    public void Says_once_that_the_stop_is_near()
    {
        WalkTo(500);

        Assert.Null(WalkTo(160));
        Assert.Equal(TourCueKind.Near, WalkTo(145)?.Kind);
        Assert.Null(WalkTo(120));
        Assert.Null(WalkTo(160));
        Assert.Null(WalkTo(140));
    }

    [Fact]
    public void Does_not_say_near_right_after_naming_a_stop_that_is_near()
    {
        Assert.Equal(TourCueKind.Next, WalkTo(120)?.Kind);
        Assert.Null(WalkTo(110));
    }

    [Fact]
    public void Stays_silent_at_the_stop() => Assert.Null(WalkTo(30));

    [Fact]
    public void Warns_a_visitor_who_walks_away_and_not_again_at_once()
    {
        WalkTo(500);
        _now += TimeSpan.FromMinutes(2);
        WalkTo(400);

        Assert.Null(WalkTo(510));
        Assert.Equal(TourCueKind.Away, WalkTo(530)?.Kind);
        Assert.Null(WalkTo(700));

        _now += TimeSpan.FromMinutes(1);
        Assert.Equal(TourCueKind.Away, WalkTo(720)?.Kind);
    }

    [Fact]
    public void Ignores_a_weak_position() => Assert.Null(WalkTo(500, accuracy: 150));

    [Fact]
    public void Names_the_following_stop()
    {
        WalkTo(500);
        var following = Stop();

        Assert.Same(following, _directions.Update(following, 10, 106, 5, _now)?.Stop);
    }

    [Fact]
    public void Says_once_that_the_tour_is_finished()
    {
        Assert.Null(_directions.Update(null, 10, 106, 5, _now));
        WalkTo(500);

        Assert.Equal(TourCueKind.Finished, _directions.Update(null, 10, 106, 5, _now)?.Kind);
        Assert.Null(_directions.Update(null, 10, 106, 5, _now));
    }

    [Fact]
    public void Is_silent_when_the_visitor_ends_the_tour()
    {
        WalkTo(500);
        _directions.Reset();

        Assert.Null(_directions.Update(null, 10, 106, 5, _now));
    }

    [Theory]
    [InlineData(1, 0, CompassDirection.North)]
    [InlineData(1, 1, CompassDirection.NorthEast)]
    [InlineData(0, 1, CompassDirection.East)]
    [InlineData(-1, 1, CompassDirection.SouthEast)]
    [InlineData(-1, 0, CompassDirection.South)]
    [InlineData(-1, -1, CompassDirection.SouthWest)]
    [InlineData(0, -1, CompassDirection.West)]
    [InlineData(1, -1, CompassDirection.NorthWest)]
    public void Knows_the_direction(int north, int east, CompassDirection expected) =>
        Assert.Equal(expected, Compass.Direction(10.77, 106.69, 10.77 + north * 0.01, 106.69 + east * 0.01));

    /// <summary>Stands this many meters south of the stop.</summary>
    private TourCue? WalkTo(double meters, double accuracy = 5) =>
        _directions.Update(_stop, _stop.Latitude - meters / MetersPerDegree, _stop.Longitude, accuracy, _now);

    private static PoiDto Stop() => new() { Id = Guid.NewGuid(), Latitude = 10.77, Longitude = 106.69, TriggerRadiusMeters = 50 };
}
