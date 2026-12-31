namespace GeoGuide.Shared;

public enum TurnSide
{
    Left,
    Right,

    /// <summary>The way goes on a little to the left, into another street.</summary>
    SlightLeft,
    SlightRight,
    Back
}

/// <summary>A place where the visitor has to choose another direction.</summary>
/// <param name="AtMeters">Meters from the start of the walk.</param>
/// <param name="EndMeters">Where the visitor is around the corner; later than the start where a wide crossing takes several bends.</param>
/// <param name="Street">The street to turn into; empty when it has no name.</param>
/// <param name="IsRoundabout">Whether the way goes around a roundabout first.</param>
/// <param name="IsSameStreet">Whether the street goes on around the corner under the same name.</param>
public sealed record Turn(double AtMeters, double EndMeters, TurnSide Side, string Street, bool IsRoundabout, bool IsSameStreet);

/// <summary>The way along the streets to one stop, and the turns on it.</summary>
public sealed class WalkRoute
{
    /// <summary>Smaller bends are the street itself or a crossing that is not quite straight.</summary>
    private const double SmallestTurnDegrees = 45;

    /// <summary>Where the name of the street changes, a smaller bend is worth a word.</summary>
    private const double SlightTurnDegrees = 25;

    /// <summary>More than this is no longer a turn to one side.</summary>
    private const double BackDegrees = 155;

    /// <summary>Bends closer together than this are one turn for someone on foot, such as the two lanes of a wide street.</summary>
    private const double OneTurnMeters = 35;

    /// <summary>The direction of a street is measured over this length, because the first meters after a corner are often crooked.</summary>
    private const double DirectionMeters = 25;

    private readonly double[] _meters;

    public WalkRoute(IReadOnlyList<WalkPoint> points)
    {
        Points = points;
        _meters = new double[points.Count];
        for (var i = 1; i < points.Count; i++)
        {
            _meters[i] = _meters[i - 1]
                + GeoDistance.Meters(points[i - 1].Latitude, points[i - 1].Longitude, points[i].Latitude, points[i].Longitude);
        }

        Turns = FindTurns();
    }

    public IReadOnlyList<WalkPoint> Points { get; }

    public double Length => _meters[^1];

    public IReadOnlyList<Turn> Turns { get; }

    /// <summary>The street the visitor is on soon after this many meters; empty when it has no name.</summary>
    public string StreetAfter(double meters)
    {
        for (var i = 0; i < Points.Count - 1; i++)
        {
            if (_meters[i + 1] > meters + 1 && Points[i].Street.Length > 0)
            {
                return _meters[i] <= meters + 2 * DirectionMeters ? Points[i].Street : string.Empty;
            }
        }

        return string.Empty;
    }

    public CompassDirection DirectionAt(double meters)
    {
        var (a, b) = (At(meters), At(meters + 2 * DirectionMeters));
        return Compass.Direction(a.Latitude, a.Longitude, b.Latitude, b.Longitude);
    }

    /// <summary>On which side of the end of the walk a position is; null when it is straight ahead or too close to tell.</summary>
    public TurnSide? SideAtEnd(double latitude, double longitude)
    {
        var (before, end) = (At(Length - DirectionMeters), Points[^1]);
        if (Length < DirectionMeters || GeoDistance.Meters(end.Latitude, end.Longitude, latitude, longitude) < 8)
        {
            return null;
        }

        var degrees = Difference(
            Compass.Degrees(before.Latitude, before.Longitude, end.Latitude, end.Longitude),
            Compass.Degrees(end.Latitude, end.Longitude, latitude, longitude));
        return Math.Abs(degrees) is < 45 or > 135 ? null : degrees < 0 ? TurnSide.Left : TurnSide.Right;
    }

    /// <summary>Where on the walk a position is, and how far beside it. Looks only at the part between the two distances.</summary>
    public (double AtMeters, double Beside) Locate(double latitude, double longitude, double from = 0, double to = double.PositiveInfinity)
    {
        var best = (AtMeters: from, Beside: double.PositiveInfinity);
        for (var i = 1; i < Points.Count; i++)
        {
            if (_meters[i] < from || _meters[i - 1] > to)
            {
                continue;
            }

            var (a, b) = (Points[i - 1], Points[i]);
            var (share, lat, lng) = StreetMap.Nearest(a.Latitude, a.Longitude, b.Latitude, b.Longitude, latitude, longitude);
            var beside = GeoDistance.Meters(latitude, longitude, lat, lng);
            if (beside < best.Beside)
            {
                best = (_meters[i - 1] + share * (_meters[i] - _meters[i - 1]), beside);
            }
        }

        return best;
    }

    /// <summary>The position this many meters from the start.</summary>
    public (double Latitude, double Longitude) At(double meters)
    {
        meters = Math.Clamp(meters, 0, Length);
        for (var i = 1; i < Points.Count; i++)
        {
            if (_meters[i] >= meters)
            {
                var step = _meters[i] - _meters[i - 1];
                var share = step == 0 ? 0 : (meters - _meters[i - 1]) / step;
                var (a, b) = (Points[i - 1], Points[i]);
                return (a.Latitude + (b.Latitude - a.Latitude) * share, a.Longitude + (b.Longitude - a.Longitude) * share);
            }
        }

        return (Points[^1].Latitude, Points[^1].Longitude);
    }

    /// <summary>The part of the way that is still in front of someone this many meters from the start.</summary>
    public IReadOnlyList<(double Latitude, double Longitude)> From(double meters) =>
        [At(meters), .. Points.Where((_, i) => _meters[i] > meters).Select(point => (point.Latitude, point.Longitude))];

    private List<Turn> FindTurns()
    {
        var turns = new List<Turn>();
        for (var i = 1; i < Points.Count - 1; i++)
        {
            // A bend without a side street needs no words.
            if (!Points[i].IsJunction || (!Points[i].IsRoundabout && !IsTurn(Bend(i, i), i, i)))
            {
                continue;
            }

            // All that belongs to this turn: the roundabout, or the next corner a few steps on.
            var last = i;
            var startsInside = Points[i - 1].IsRoundabout;
            var isRoundabout = Points[i].IsRoundabout && !startsInside;
            for (var next = i + 1; next < Points.Count - 1; next++)
            {
                if (Points[next - 1].IsRoundabout)
                {
                    last = next;
                    isRoundabout = !startsInside;
                }
                else if (_meters[next] - _meters[last] > OneTurnMeters)
                {
                    break;
                }
                else if (Points[next].IsRoundabout || (Points[next].IsJunction && Math.Abs(Bend(next, next)) >= SmallestTurnDegrees))
                {
                    last = next;
                }
            }

            var degrees = Bend(i, last);
            if (IsTurn(degrees, i, last))
            {
                var side = Math.Abs(degrees) switch
                {
                    > BackDegrees => TurnSide.Back,
                    >= SmallestTurnDegrees => degrees < 0 ? TurnSide.Left : TurnSide.Right,
                    _ => degrees < 0 ? TurnSide.SlightLeft : TurnSide.SlightRight
                };
                var street = StreetAfter(_meters[last]);
                turns.Add(new Turn(_meters[i], _meters[last], side, street, isRoundabout, street.Length > 0 && Points[i - 1].Street == street));
            }

            i = last;
        }

        return turns;
    }

    private bool IsTurn(double degrees, int first, int last)
    {
        var (before, after) = (Points[first - 1].Street, StreetAfter(_meters[last]));
        return Math.Abs(degrees) >= SmallestTurnDegrees
            || (Math.Abs(degrees) >= SlightTurnDegrees && after.Length > 0 && before != after);
    }

    /// <summary>How the direction changes between the way to one point and the way from another; negative to the left.</summary>
    private double Bend(int first, int last)
    {
        var (a, b) = (At(_meters[first] - DirectionMeters), At(_meters[last] + DirectionMeters));
        return Difference(
            Compass.Degrees(a.Latitude, a.Longitude, Points[first].Latitude, Points[first].Longitude),
            Compass.Degrees(Points[last].Latitude, Points[last].Longitude, b.Latitude, b.Longitude));
    }

    private static double Difference(double from, double to) => (to - from + 540) % 360 - 180;
}
