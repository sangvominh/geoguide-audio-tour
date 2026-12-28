using GeoGuide.Shared;

namespace GeoGuide.Tests;

public class AutoPlayRuleTests
{
    private const double Latitude = 10.77;
    private const double Longitude = 106.69;
    private const double MetersPerDegree = 111_195;

    private static readonly DateTimeOffset Start = new(2026, 1, 1, 8, 0, 0, TimeSpan.Zero);

    private readonly AutoPlayRule _rule = new();

    [Fact]
    public void Plays_after_the_visitor_has_stayed_inside_the_radius()
    {
        var poi = PoiAt(meters: 0);

        Assert.Null(Update([poi], meters: 20, seconds: 0));
        Assert.Null(Update([poi], meters: 20, seconds: 5));
        Assert.Same(poi, Update([poi], meters: 20, seconds: 8));
    }

    [Fact]
    public void Stays_silent_outside_the_radius()
    {
        var poi = PoiAt(meters: 0);

        Update([poi], meters: 80, seconds: 0);
        Assert.Null(Update([poi], meters: 80, seconds: 60));
    }

    [Fact]
    public void Passing_by_quickly_does_not_count_as_a_stay()
    {
        var poi = PoiAt(meters: 0);

        Update([poi], meters: 20, seconds: 0);
        Update([poi], meters: 80, seconds: 5);
        Assert.Null(Update([poi], meters: 20, seconds: 10));
    }

    [Fact]
    public void Does_not_repeat_while_the_visitor_stays()
    {
        var poi = PoiAt(meters: 0);
        PlayOnce(poi);

        Assert.Null(Update([poi], meters: 20, seconds: 3600));
    }

    [Fact]
    public void Plays_again_after_leaving_and_the_cooldown()
    {
        var poi = PoiAt(meters: 0);
        PlayOnce(poi);

        // Back too early: 5 minutes have not passed.
        Update([poi], meters: 80, seconds: 60);
        Update([poi], meters: 20, seconds: 70);
        Assert.Null(Update([poi], meters: 20, seconds: 90));

        Update([poi], meters: 80, seconds: 400);
        Update([poi], meters: 20, seconds: 410);
        Assert.Same(poi, Update([poi], meters: 20, seconds: 420));
    }

    [Fact]
    public void Chooses_the_nearest_place_then_the_other_one()
    {
        var far = PoiAt(meters: 0);
        var near = PoiAt(meters: 30);

        Update([far, near], meters: 25, seconds: 0);
        Assert.Same(near, Update([far, near], meters: 25, seconds: 10));
        Assert.Same(far, Update([far, near], meters: 25, seconds: 20));
    }

    [Fact]
    public void A_place_reached_during_another_narration_plays_afterwards()
    {
        var poi = PoiAt(meters: 0);

        Update([poi], meters: 20, seconds: 0, canPlay: false);
        Assert.Null(Update([poi], meters: 20, seconds: 10, canPlay: false));
        Assert.Same(poi, Update([poi], meters: 20, seconds: 13));
    }

    [Fact]
    public void A_place_that_cannot_be_read_does_not_hold_back_the_others()
    {
        var near = PoiAt(meters: 20);
        var far = PoiAt(meters: 0);
        PoiDto? UpdateAt(int seconds, Func<PoiDto, bool> canPlay) =>
            _rule.Update([near, far], near.Latitude, Longitude, 10, Start.AddSeconds(seconds), canPlay);

        UpdateAt(0, poi => poi != near);
        Assert.Same(far, UpdateAt(10, poi => poi != near));

        // Once its voice is installed, the visitor hears it without leaving first.
        Assert.Same(near, UpdateAt(20, _ => true));
    }

    [Fact]
    public void Ignores_an_inaccurate_reading()
    {
        var poi = PoiAt(meters: 0);

        Update([poi], meters: 20, seconds: 0);
        Assert.Null(Update([poi], meters: 20, seconds: 10, accuracy: 500));
        Assert.Same(poi, Update([poi], meters: 20, seconds: 13));
    }

    [Fact]
    public void A_narration_the_visitor_started_does_not_repeat_by_itself()
    {
        var poi = PoiAt(meters: 0);

        Update([poi], meters: 20, seconds: 0);
        _rule.MarkPlayed(poi.Id, Start.AddSeconds(2));
        Assert.Null(Update([poi], meters: 20, seconds: 10));
    }

    [Fact]
    public void Tries_a_failed_place_again_but_not_forever()
    {
        var poi = PoiAt(meters: 0);
        Update([poi], meters: 20, seconds: 0);

        for (var attempt = 1; attempt <= AutoPlayRule.MaximumAttempts; attempt++)
        {
            Assert.Same(poi, Update([poi], meters: 20, seconds: 10 * attempt));
            _rule.MarkFailed(poi.Id);
        }

        Assert.Null(Update([poi], meters: 20, seconds: 600));
    }

    private void PlayOnce(PoiDto poi)
    {
        Update([poi], meters: 20, seconds: 0);
        Assert.Same(poi, Update([poi], meters: 20, seconds: 10));
    }

    private PoiDto? Update(PoiDto[] pois, double meters, int seconds, double accuracy = 10, bool canPlay = true) =>
        _rule.Update(pois, Latitude + meters / MetersPerDegree, Longitude, accuracy, Start.AddSeconds(seconds), _ => canPlay);

    private static PoiDto PoiAt(double meters) => new()
    {
        Id = Guid.NewGuid(),
        Name = "Test",
        Latitude = Latitude + meters / MetersPerDegree,
        Longitude = Longitude,
        TriggerRadiusMeters = 50,
        CooldownMinutes = 5
    };
}
