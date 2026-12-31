using System.Globalization;
using System.Text.Json;
using GeoGuide.Shared;

namespace GeoGuide.Tests;

/// <summary>Uses the street map and the tours that the app takes along.</summary>
public class StreetTests
{
    private static readonly StreetMap Streets = LoadStreets();
    private static readonly List<PoiDto> Places = Read<PoiDto>("poi-fallback.json");
    private static readonly List<TourDto> Tours = Read<TourDto>("tour-fallback.json");

    private DateTimeOffset _now = DateTimeOffset.Parse("2027-01-01T09:00:00+07:00");

    public static TheoryData<string> TourNames => [.. Tours.Select(tour => tour.Name)];

    [Fact]
    public void Every_place_is_near_a_street_that_leads_away_from_it() => Assert.All(Places, place =>
        Assert.NotNull(Streets.Walk(place.Latitude, place.Longitude, place.Latitude + 0.003, place.Longitude + 0.003)));

    [Fact]
    public void Distances_to_many_places_are_those_of_the_walks()
    {
        foreach (var from in Places)
        {
            var meters = Streets.MetersTo(from.Latitude, from.Longitude, Places);
            Assert.All(Places.Zip(meters), item =>
            {
                var walk = Streets.Walk(from.Latitude, from.Longitude, item.First.Latitude, item.First.Longitude);
                Assert.Equal(walk is null, item.Second is null);
                if (walk is { Count: > 1 } && item.First != from)
                {
                    Assert.InRange(item.Second!.Value - new WalkRoute(walk).Length, -1, 120);
                }
            });
        }
    }

    /// <summary>A large building can be far from its street. The radius has to reach the visitor on the pavement.</summary>
    [Fact]
    public void Every_place_is_read_to_a_visitor_on_the_street_in_front() => Assert.All(Places, place => Assert.All(
        Places.Where(from => from != place).OrderBy(from => Meters(from, place)).Take(5), from =>
        {
            if (Streets.Walk(from.Latitude, from.Longitude, place.Latitude, place.Longitude) is { } walk)
            {
                var beside = GeoDistance.Meters(walk[^1].Latitude, walk[^1].Longitude, place.Latitude, place.Longitude);
                Assert.True(beside <= place.TriggerRadiusMeters - 5, $"{place.Name} is {beside:0} m from the way from {from.Name}");
            }
        }));

    private static double Meters(PoiDto a, PoiDto b) => GeoDistance.Meters(a.Latitude, a.Longitude, b.Latitude, b.Longitude);

    [Fact]
    public void The_length_of_a_tour_is_that_of_its_streets()
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        foreach (var tour in Tours)
        {
            var stops = TourWalk.StopsOf(tour, Places);
            var straight = TourWalk.LengthMeters(stops);
            Assert.InRange(TourWalk.LengthMeters(stops, Streets), straight * 1.05, straight * 1.8);
        }

        // The list of tours waits for this.
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(1), $"Took {watch.Elapsed}");
    }

    [Fact]
    public void A_direction_can_be_heard_again_from_where_the_visitor_is()
    {
        var market = Place("Chợ Bến Thành");
        var museum = Place("Bảo tàng Thành phố Hồ Chí Minh");
        var directions = new TourDirections { Streets = Streets };
        Assert.Null(directions.Again());

        var first = directions.Update(museum, market.Latitude, market.Longitude, 8, _now);
        var again = directions.Again();
        Assert.Equal(first!.Way, again!.Way);
        Assert.Equal(TourCueKind.Next, again.Kind);

        // Right before a turn, that turn is what matters. Asking does not count as having told it.
        var turn = directions.Route!.Turns[0];
        var corner = directions.Route.At(turn.AtMeters - 20);
        var told = directions.Update(museum, corner.Latitude, corner.Longitude, 8, _now += TimeSpan.FromMinutes(1));
        Assert.Equal(told!.Turn, directions.Again()!.Turn);
        Assert.Equal(TourCueKind.Turn, directions.Again()!.Kind);
    }

    [Fact]
    public void There_is_no_way_outside_the_map() =>
        Assert.Null(Streets.Walk(10.9, 106.6, Places[0].Latitude, Places[0].Longitude));

    [Theory]
    [MemberData(nameof(TourNames))]
    public void A_tour_is_led_from_stop_to_stop_along_the_streets(string tour)
    {
        var stops = TourWalk.StopsOf(Tours.Single(t => t.Name == tour), Places);
        var directions = new TourDirections { Streets = Streets };
        var here = (stops[0].Latitude, stops[0].Longitude);

        foreach (var stop in stops.Skip(1))
        {
            var straight = GeoDistance.Meters(here.Latitude, here.Longitude, stop.Latitude, stop.Longitude);
            var route = new WalkRoute(Streets.Walk(here.Latitude, here.Longitude, stop.Latitude, stop.Longitude)!);
            var cues = WalkAlong(route, stop, directions, out here);

            // The visitor starts on the street, up to a block away from the middle of the last place.
            Assert.InRange(route.Length, straight - 250, straight * 2 + 200);
            Assert.True(cues.Count == 0 || cues[0].Cue.Kind == TourCueKind.Next, stop.Name);
            Assert.DoesNotContain(cues, cue => cue.Cue.Kind == TourCueKind.Away);
            Assert.True(cues.Count(cue => cue.Cue.Kind == TourCueKind.Near) <= 1, stop.Name);

            // Every turn is told once, before the visitor gets there; positions are wrong by some meters.
            var told = cues.Where(cue => cue.Cue.Kind == TourCueKind.Turn).ToList();
            Assert.Equal(told.Count, told.Select(cue => cue.Cue.Turn).Distinct().Count());
            Assert.All(told, cue => Assert.InRange(cue.Cue.Turn!.AtMeters - cue.AtMeters, 0, TourDirections.TurnMeters + 15));
        }
    }

    [Theory]
    [MemberData(nameof(TourNames))]
    public void Every_stop_is_read_in_its_turn_to_a_visitor_who_follows_the_way(string tour)
    {
        var stops = TourWalk.StopsOf(Tours.Single(t => t.Name == tour), Places);
        var directions = new TourDirections { Streets = Streets };
        var rule = new AutoPlayRule();
        rule.MarkPlayed(stops[0].Id, _now);
        var here = (stops[0].Latitude, stops[0].Longitude);

        foreach (var stop in stops.Skip(1))
        {
            _now += TimeSpan.FromMinutes(1);
            var route = new WalkRoute(Streets.Walk(here.Latitude, here.Longitude, stop.Latitude, stop.Longitude)!);
            PoiDto? read = null;

            // Two minutes longer than the walk takes.
            for (var meters = 0.0; read is null && meters < route.Length + 144; meters += 3.6)
            {
                here = route.At(Math.Min(meters, route.Length));
                _now += TimeSpan.FromSeconds(3);
                directions.Update(stop, here.Latitude, here.Longitude, 8, _now);
                read = rule.Update(
                    stops, here.Latitude, here.Longitude, 8, _now, directions.MayTellAbout, directions.ArrivedAt);
            }

            Assert.Equal(stop.Name, read?.Name);
        }
    }

    /// <summary>
    /// The virtual phones walk the first tour along this file: stop, longitude and latitude, every 5 meters.
    /// Set UPDATE_WALK to the path of the file to write it again after the tour or the streets changed.
    /// </summary>
    [Fact]
    public void The_virtual_phones_walk_along_the_streets()
    {
        var stops = TourWalk.StopsOf(Tours[0], Places);
        var lines = new List<string>();
        var here = (stops[0].Latitude, stops[0].Longitude);
        for (var i = 1; i < stops.Count; i++)
        {
            var route = new WalkRoute(Streets.Walk(here.Latitude, here.Longitude, stops[i].Latitude, stops[i].Longitude)!);
            for (var meters = 0.0; meters < route.Length + 5; meters += 5)
            {
                here = route.At(meters);
                lines.Add(string.Create(CultureInfo.InvariantCulture, $"{i + 1} {here.Longitude:0.000000} {here.Latitude:0.000000}"));
            }
        }

        if (Environment.GetEnvironmentVariable("UPDATE_WALK") is { Length: > 0 } path)
        {
            File.WriteAllLines(path, lines);
            return;
        }

        Assert.Equal(lines, File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "centre-tour-walk.txt")));
    }

    [Fact]
    public void Names_the_streets_from_the_market_to_the_museum()
    {
        var (market, museum) = (Place("Chợ Bến Thành"), Place("Bảo tàng Thành phố Hồ Chí Minh"));
        var route = new WalkRoute(Streets.Walk(market.Latitude, market.Longitude, museum.Latitude, museum.Longitude)!);
        var cues = WalkAlong(route, museum, new TourDirections { Streets = Streets }, out _);

        Assert.Equal([TourCueKind.Next, TourCueKind.Turn, TourCueKind.Near], cues.Select(cue => cue.Cue.Kind));
        Assert.Equal("Thủ Khoa Huân", cues[0].Cue.Way!.Street);
        Assert.Equal((TurnSide.Right, "Lý Tự Trọng"), (cues[1].Cue.Turn!.Side, cues[1].Cue.Turn!.Street));
        Assert.Equal(TurnSide.Right, cues[2].Cue.Side);
    }

    [Fact]
    public void A_visitor_who_misses_a_turn_gets_a_new_way_from_there()
    {
        var (hall, theatre) = (Place("Trụ sở Ủy ban nhân dân Thành phố"), Place("Nhà hát Thành phố"));
        var directions = new TourDirections { Streets = Streets };
        var right = new WalkRoute(Streets.Walk(hall.Latitude, hall.Longitude, theatre.Latitude, theatre.Longitude)!);
        var turn = right.Turns[0];

        // Straight on along Lê Thánh Tôn, past Đồng Khởi.
        var (a, b) = (right.At(turn.AtMeters - 60), right.At(turn.AtMeters));
        var cues = new List<TourCue>();
        for (var step = 0.0; step < 5; step += 0.06)
        {
            _now += TimeSpan.FromSeconds(3);
            var cue = directions.Update(
                theatre, a.Latitude + (b.Latitude - a.Latitude) * step, a.Longitude + (b.Longitude - a.Longitude) * step, 8, _now);
            if (cue is not null)
            {
                cues.Add(cue);
            }
        }

        var away = cues.First(cue => cue.Kind == TourCueKind.Away);
        Assert.NotNull(away.Way);
        Assert.NotSame(right, directions.Route);
        Assert.InRange(cues.Count(cue => cue.Kind == TourCueKind.Away), 1, 3);
    }

    [Fact]
    public void Nothing_is_said_over_a_story_but_the_way_is_followed()
    {
        var (market, museum) = (Place("Chợ Bến Thành"), Place("Bảo tàng Thành phố Hồ Chí Minh"));
        var directions = new TourDirections { Streets = Streets };

        Assert.Null(directions.Update(museum, market.Latitude, market.Longitude, 8, _now, canSpeak: false));
        Assert.NotNull(directions.Ahead);
        Assert.NotEmpty(directions.Remaining);
        Assert.Equal(TourCueKind.Next, directions.Update(museum, market.Latitude, market.Longitude, 8, _now)?.Kind);
    }

    [Fact]
    public void Someone_far_away_hears_the_direction_and_then_the_way_after_coming_closer()
    {
        var market = Place("Chợ Bến Thành");
        var directions = new TourDirections { Streets = Streets };

        var far = directions.Update(market, 10.9, 106.6, 8, _now);
        Assert.Equal((TourCueKind.Next, null), (far!.Kind, far.Way));

        _now += TimeSpan.FromMinutes(20);
        var close = directions.Update(market, 10.7797, 106.6990, 8, _now);
        Assert.Equal(TourCueKind.Next, close?.Kind);
        Assert.NotNull(close!.Way);
    }

    /// <summary>Walks at 1.2 m a second, with positions up to 8 m beside the street, until the stop is read.</summary>
    private List<(double AtMeters, TourCue Cue)> WalkAlong(
        WalkRoute route, PoiDto stop, TourDirections directions, out (double Latitude, double Longitude) end)
    {
        const double degreesPerMeter = 1 / 111_195.0;
        var random = new Random(1);
        var cues = new List<(double, TourCue)>();
        end = route.At(0);

        // The visitor listened to the last stop first.
        _now += TimeSpan.FromMinutes(1);
        for (var meters = 0.0; meters <= route.Length; meters += 3.6)
        {
            end = route.At(meters);
            _now += TimeSpan.FromSeconds(3);
            var cue = directions.Update(
                stop, end.Latitude + Wrong() * degreesPerMeter, end.Longitude + Wrong() * degreesPerMeter, 8, _now);
            if (cue is not null)
            {
                cues.Add((meters, cue));
            }

            if (GeoDistance.Meters(end.Latitude, end.Longitude, stop.Latitude, stop.Longitude) <= stop.TriggerRadiusMeters)
            {
                break;
            }
        }

        return cues;

        double Wrong() => (random.NextDouble() - 0.5) * 11;
    }

    private static PoiDto Place(string name) => Places.Single(place => place.Name == name);

    private static StreetMap LoadStreets()
    {
        using var file = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "streets.json"));
        return StreetMap.Load(file);
    }

    private static List<T> Read<T>(string file) => JsonSerializer.Deserialize<List<T>>(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, file)), JsonSerializerOptions.Web)!;
}
