using System.Numerics;

namespace GeoGuide.Shared;

/// <summary>A tour made for one visitor: where to go and how long it takes from where the visitor stands.</summary>
public sealed record TourPlan(IReadOnlyList<PoiDto> Stops, double WalkMeters, TimeSpan Listening, TimeSpan LookingAround)
{
    public TimeSpan Walking => TourPlanner.WalkingTime(WalkMeters);

    public TimeSpan Total => Walking + Listening + LookingAround;
}

/// <summary>
/// Makes a walk that starts where the visitor stands and ends at its last stop within the time the visitor has.
/// It works on the phone without internet. Where it does not know the streets it estimates them on the long side:
/// a visitor who finishes early is better off than one who misses the last stop.
/// </summary>
public static class TourPlanner
{
    /// <summary>One place is a visit, not a tour.</summary>
    public const int FewestStops = 2;

    /// <summary>Time at every stop to look around, besides listening.</summary>
    public static readonly TimeSpan LookAround = TimeSpan.FromMinutes(2);

    /// <summary>
    /// Streets are longer than a straight line: usually 1.3 times in the centre of Saigon, but up to 1.9 times across the
    /// canal or around a closed block. With 1.7 whole tours stay within the time; with 1.4 some took 5 minutes too long.
    /// </summary>
    private const double StreetFactor = 1.7;

    /// <summary>Known streets are a little longer on foot too: around parked motorbikes and over to the crossing.</summary>
    private const double KnownStreetFactor = 1.05;

    /// <summary>Meters, more than anyone walks: the other side of the Saigon River.</summary>
    private const double Unreachable = 1_000_000;

    /// <summary>4 km an hour, a stroll that includes waiting to cross the street.</summary>
    private const double WalkMetersPerMinute = 4000 / 60.0;

    /// <summary>Words, or Vietnamese syllables, that a slow voice reads.</summary>
    private const double SpokenWordsPerMinute = 130;

    /// <summary>A visitor who spends more of the time than this on reaching the first stop is too far away.</summary>
    private const double LargestShareBeforeFirstStop = 0.5;

    /// <summary>The time to compare every order doubles with each place, so only the nearest ones are considered.</summary>
    private const int MostStops = 14;

    /// <summary>
    /// Returns the tour with the most stops, and of those the quickest.
    /// Null when the visitor is too far away to reach <see cref="FewestStops"/> places in time.
    /// </summary>
    /// <param name="streets">Null while they are not loaded.</param>
    public static TourPlan? Plan(
        double latitude, double longitude, IEnumerable<PoiDto> pois, string language, TimeSpan available, StreetMap? streets = null)
    {
        // Places that cannot be reached even in a straight line are not worth a search.
        var all = pois
            .Where(poi => WalkingTime(GeoDistance.Meters(latitude, longitude, poi.Latitude, poi.Longitude)) <= available)
            .ToList();
        var places = all
            .Zip(StreetMeters(latitude, longitude, all, streets), (poi, meters) => (Poi: poi, Meters: meters))
            .Where(place => WalkingTime(place.Meters) <= available)
            .OrderBy(place => place.Meters)
            .Take(MostStops)
            .ToList();

        var between = places
            .Select(from => StreetMeters(from.Poi.Latitude, from.Poi.Longitude, places.Select(to => to.Poi).ToList(), streets))
            .ToList();
        var order = BestOrder(places, between, language, available);
        if (order.Count == 0)
        {
            return null;
        }

        var stops = order.Select(i => places[i].Poi).ToList();
        return new TourPlan(
            stops,
            places[order[0]].Meters
                + order.Zip(order.Skip(1), (from, to) => between[from][to]).Sum(),
            stops.Aggregate(TimeSpan.Zero, (sum, stop) => sum + ListeningTime(stop, language)),
            LookAround * stops.Count);
    }

    public static TimeSpan WalkingTime(double streetMeters) => TimeSpan.FromMinutes(streetMeters / WalkMetersPerMinute);

    /// <summary>An estimate for the story that starts by itself. The length of a recording is not known before it plays.</summary>
    public static TimeSpan ListeningTime(PoiDto poi, string language)
    {
        var words = Story.Of(poi, language)[0].Script.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
        return TimeSpan.FromMinutes(words / SpokenWordsPerMinute);
    }

    /// <summary>
    /// Finds, for every set of places that fits in the time and every last stop, the quickest order to visit them,
    /// and returns the best of these orders; empty when there is none.
    /// A set is a number whose bit i says that place i is in it; larger sets are built from smaller ones.
    /// </summary>
    private static IReadOnlyList<int> BestOrder(
        IReadOnlyList<(PoiDto Poi, double Meters)> places, IReadOnlyList<IReadOnlyList<double>> between, string language, TimeSpan available)
    {
        var count = places.Count;
        var atStop = places.Select(place => (ListeningTime(place.Poi, language) + LookAround).TotalMinutes).ToArray();
        var walkMinutes = between.Select(row => row.Select(meters => WalkingTime(meters).TotalMinutes).ToArray()).ToArray();
        var minutes = new double[1 << count, count];
        var previous = new int[1 << count, count];
        var best = (Stops: 0, Minutes: double.PositiveInfinity, Set: 0, Last: -1);

        for (var set = 1; set < 1 << count; set++)
        {
            for (var last = 0; last < count; last++)
            {
                minutes[set, last] = double.PositiveInfinity;
                if ((set & 1 << last) == 0)
                {
                    continue;
                }

                var before = set & ~(1 << last);
                if (before == 0)
                {
                    var walk = WalkingTime(places[last].Meters);
                    if (walk <= available * LargestShareBeforeFirstStop)
                    {
                        minutes[set, last] = walk.TotalMinutes + atStop[last];
                        previous[set, last] = -1;
                    }
                }

                for (var from = 0; from < count; from++)
                {
                    if ((before & 1 << from) == 0 || double.IsInfinity(minutes[before, from]))
                    {
                        continue;
                    }

                    var total = minutes[before, from] + walkMinutes[from][last] + atStop[last];
                    if (total <= available.TotalMinutes && total < minutes[set, last])
                    {
                        minutes[set, last] = total;
                        previous[set, last] = from;
                    }
                }

                var stops = BitOperations.PopCount((uint)set);
                if (stops >= FewestStops
                    && !double.IsInfinity(minutes[set, last])
                    && (stops > best.Stops || (stops == best.Stops && minutes[set, last] < best.Minutes)))
                {
                    best = (stops, minutes[set, last], set, last);
                }
            }
        }

        return OrderOf(previous, best.Set, best.Last);
    }

    private static List<int> OrderOf(int[,] previous, int set, int last)
    {
        var stops = new List<int>();
        while (last >= 0)
        {
            stops.Insert(0, last);
            var from = previous[set, last];
            set &= ~(1 << last);
            last = from;
        }

        return stops;
    }

    private static IReadOnlyList<double> StreetMeters(
        double latitude, double longitude, IReadOnlyList<PoiDto> places, StreetMap? streets)
    {
        var known = streets?.MetersTo(latitude, longitude, places);
        return places.Select((place, i) => known?[i] * KnownStreetFactor ?? Estimate(latitude, longitude, place)).ToList();
    }

    private static double Estimate(double latitude, double longitude, PoiDto to) =>
        SaigonRiver.IsBetween(latitude, longitude, to.Latitude, to.Longitude)
            ? Unreachable
            : GeoDistance.Meters(latitude, longitude, to.Latitude, to.Longitude) * StreetFactor;
}
