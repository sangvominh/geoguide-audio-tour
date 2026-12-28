using System.Text.Json;
using GeoGuide.Shared;

namespace GeoGuide.Tests;

/// <summary>
/// Makes tours from the real places and walks them along the real streets, which the app does not know.
/// </summary>
public class TourPlannerTests
{
    /// <summary>Same as in the app: 4 km an hour.</summary>
    private const double MetersPerMinute = 4000 / 60.0;

    private static readonly int[] TimeChoices = [30, 45, 90];
    private static readonly Streets Map = Read<Streets>("street-distances.json");

    /// <summary>A place added later is left out until its distances are measured too.</summary>
    private static readonly List<PoiDto> Places =
        [.. Read<List<PoiDto>>("poi-fallback.json").Where(place => Map.Places.Contains(place.Name))];

    public static TheoryData<string, int, string> Choices()
    {
        var data = new TheoryData<string, int, string>();
        foreach (var start in Map.Starts)
        {
            foreach (var minutes in TimeChoices)
            {
                data.Add(start.Name, minutes, Languages.Vietnamese);
                data.Add(start.Name, minutes, Languages.English);
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Choices))]
    public void Walking_and_listening_fit_in_the_chosen_time(string startName, int minutes, string language)
    {
        var start = Map.Starts.Single(s => s.Name == startName);
        var plan = Plan(start.Latitude, start.Longitude, minutes, language);

        if (plan is null)
        {
            // The app estimates on the long side, so it may refuse a tour that would only just fit.
            Assert.True(QuickestPairOnStreets(start, language) > minutes * 0.8, "There was plenty of time for two places");
            return;
        }

        Assert.True(plan.Stops.Count >= TourPlanner.FewestStops);
        Assert.Equal(plan.Stops.Count, plan.Stops.Distinct().Count());
        Assert.True(plan.Total <= TimeSpan.FromMinutes(minutes), $"The app promises {plan.Total}");

        var walked = MetersOnStreets(start, plan.Stops) / MetersPerMinute;
        var onStreets = walked + (plan.Listening + plan.LookingAround).TotalMinutes;
        Assert.True(onStreets <= minutes, $"{onStreets:0.0} minutes: {string.Join(", ", plan.Stops.Select(s => s.Name))}");
    }

    [Fact]
    public void More_time_never_gives_fewer_stops()
    {
        foreach (var start in Map.Starts)
        {
            var counts = TimeChoices
                .Select(minutes => Plan(start.Latitude, start.Longitude, minutes)?.Stops.Count ?? 0)
                .ToList();
            Assert.Equal(counts.Order(), counts);
            Assert.True(counts[^1] > counts[0]);
        }
    }

    [Theory]
    [InlineData(10.8188, 106.6519)] // Tan Son Nhat airport
    [InlineData(10.9000, 106.6000)]
    [InlineData(10.7716, 106.7097)] // The riverside park in Thu Thiem, 500 m from the centre across the river
    [InlineData(21.0285, 105.8542)] // Hanoi
    public void Makes_no_tour_when_the_visitor_is_too_far_away(double latitude, double longitude) =>
        Assert.All(TimeChoices, minutes => Assert.Null(Plan(latitude, longitude, minutes)));

    [Fact]
    public void Makes_no_tour_that_is_mostly_the_way_to_the_first_stop()
    {
        // Two places next to each other, 30 minutes away: they fit in 45 minutes, but nearly all of it is the way there.
        PoiDto[] places = [At("A", 10.7806), At("B", 10.7807)];

        Assert.Null(TourPlanner.Plan(10.77, 106.7, places, Languages.Vietnamese, TimeSpan.FromMinutes(45)));
        Assert.NotNull(TourPlanner.Plan(10.77, 106.7, places, Languages.Vietnamese, TimeSpan.FromMinutes(90)));
    }

    [Fact]
    public void Visits_the_stops_in_the_quickest_order()
    {
        PoiDto[] line = [At("C", 10.7730), At("A", 10.7710), At("B", 10.7720)];
        var plan = TourPlanner.Plan(10.77, 106.7, line, Languages.Vietnamese, TimeSpan.FromMinutes(45));

        Assert.Equal(["A", "B", "C"], plan!.Stops.Select(stop => stop.Name));
    }

    [Fact]
    public void One_place_is_not_a_tour() =>
        Assert.Null(TourPlanner.Plan(10.77, 106.7, [At("A", 10.77)], Languages.Vietnamese, TimeSpan.FromMinutes(90)));

    [Fact]
    public void Many_places_nearby_do_not_slow_it_down()
    {
        var many = Enumerable.Range(0, 200).Select(i => At($"{i}", 10.77 + i * 0.0001)).ToList();
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var plan = TourPlanner.Plan(10.77, 106.7, many, Languages.Vietnamese, TimeSpan.FromMinutes(90));

        Assert.True(plan!.Stops.Count >= 10);
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(2), $"Took {watch.Elapsed}");
    }

    private static TourPlan? Plan(double latitude, double longitude, int minutes, string language = Languages.Vietnamese) =>
        TourPlanner.Plan(latitude, longitude, Places, language, TimeSpan.FromMinutes(minutes));

    private static double MetersOnStreets(Start start, IReadOnlyList<PoiDto> stops)
    {
        var rows = stops.Select(stop => Map.Places.IndexOf(stop.Name)).ToList();
        return start.ToPlaces[rows[0]] + rows.Zip(rows.Skip(1), (from, to) => Map.Between[from][to]).Sum();
    }

    private static double QuickestPairOnStreets(Start start, string language) => (
        from first in Places
        from second in Places
        where first != second
        select MetersOnStreets(start, [first, second]) / MetersPerMinute
            + (TourPlanner.ListeningTime(first, language) + TourPlanner.ListeningTime(second, language)
                + TourPlanner.LookAround * 2).TotalMinutes).Min();

    private static PoiDto At(string name, double latitude) =>
        new() { Id = Guid.NewGuid(), Name = name, Latitude = latitude, Longitude = 106.7 };

    private static T Read<T>(string file) =>
        JsonSerializer.Deserialize<T>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, file)), JsonSerializerOptions.Web)!;

    private sealed record Streets(List<string> Places, List<List<double>> Between, List<Start> Starts);

    private sealed record Start(string Name, double Latitude, double Longitude, List<double> ToPlaces);
}
