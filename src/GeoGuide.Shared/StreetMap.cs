using System.Text.Json;

namespace GeoGuide.Shared;

/// <summary>A point of a walk. <paramref name="Street"/> names the street that leads to the next point; empty when it has no name.</summary>
/// <param name="IsJunction">Whether the visitor could leave the walk here.</param>
/// <param name="IsRoundabout">Whether the way to the next point is part of a roundabout.</param>
public sealed record WalkPoint(double Latitude, double Longitude, string Street, bool IsJunction, bool IsRoundabout);

/// <summary>
/// The streets around the places, from OpenStreetMap. It finds the way on the phone, without internet.
/// The file is made by tools/streets/make.py.
/// </summary>
public sealed class StreetMap
{
    /// <summary>A visitor or a place farther than this from every street is not on this map.</summary>
    private const double FarthestStreetMeters = 200;

    /// <summary>Other streets this much farther than the nearest one can be the right one too: positions are not exact.</summary>
    private const double SnapMarginMeters = 25;

    /// <summary>A meter next to the streets counts as this many, so that a walk follows the streets as long as it can.</summary>
    private const double OffStreetFactor = 3;

    /// <summary>An alley without a name is hard to describe and can be private, so it has to save some way.</summary>
    private const double AlleyFactor = 1.3;

    private const int RoundaboutKind = 2, AlleyKind = 1;
    private const double CellDegrees = 0.002;

    private readonly (double Latitude, double Longitude)[] _nodes;
    private readonly Edge[] _edges;
    private readonly List<int>[] _edgesAt;
    private readonly Dictionary<(int, int), List<int>> _cells = [];

    private sealed record Edge(int From, int To, string Street, int Kind, (double Latitude, double Longitude)[] Points, double[] Meters)
    {
        public double Length => Meters[^1];
        public double Cost(double meters) => Kind == AlleyKind ? meters * AlleyFactor : meters;
    }

    /// <summary>The nearest point of an edge to a position: between two of its points, this many meters from its start.</summary>
    private sealed record Snap(int Edge, double Along, double Away, double Latitude, double Longitude);

    private sealed record Data(string[] Names, int[] Nodes, int[][] Edges);

    private StreetMap(Data data)
    {
        _nodes = new (double, double)[data.Nodes.Length / 2];
        int latitude = 0, longitude = 0;
        for (var i = 0; i < _nodes.Length; i++)
        {
            latitude += data.Nodes[2 * i];
            longitude += data.Nodes[2 * i + 1];
            _nodes[i] = (latitude / 1e5, longitude / 1e5);
        }

        _edgesAt = _nodes.Select(_ => new List<int>()).ToArray();
        _edges = data.Edges.Select(ToEdge).ToArray();
        for (var i = 0; i < _edges.Length; i++)
        {
            _edgesAt[_edges[i].From].Add(i);
            _edgesAt[_edges[i].To].Add(i);
            foreach (var cell in _edges[i].Points.Zip(_edges[i].Points.Skip(1)).SelectMany(CellsOf).Distinct())
            {
                if (!_cells.TryGetValue(cell, out var edges))
                {
                    _cells[cell] = edges = [];
                }

                edges.Add(i);
            }
        }

        // An edge is: from, to, name, kind, then the points in between as steps from the previous one.
        Edge ToEdge(int[] edge)
        {
            var points = new List<(double Latitude, double Longitude)> { _nodes[edge[0]] };
            for (var i = 4; i < edge.Length; i += 2)
            {
                points.Add((points[^1].Latitude + edge[i] / 1e5, points[^1].Longitude + edge[i + 1] / 1e5));
            }

            points.Add(_nodes[edge[1]]);
            var meters = new double[points.Count];
            for (var i = 1; i < points.Count; i++)
            {
                meters[i] = meters[i - 1] + Meters(points[i - 1], points[i]);
            }

            return new Edge(edge[0], edge[1], data.Names[edge[2]], edge[3], [.. points], meters);
        }
    }

    public static StreetMap Load(Stream json) =>
        new(JsonSerializer.Deserialize<Data>(json, JsonSerializerOptions.Web) ?? throw new InvalidDataException("No streets"));

    /// <summary>The shortest walk to a place. Null when one of the two is not on this map or no street joins them.</summary>
    /// <returns>Points along the streets, from beside the visitor to beside the place.</returns>
    public IReadOnlyList<WalkPoint>? Walk(double fromLatitude, double fromLongitude, double toLatitude, double toLongitude)
    {
        var starts = SnapsNear(fromLatitude, fromLongitude);
        var ends = SnapsNear(toLatitude, toLongitude);
        if (starts.Count == 0 || ends.Count == 0)
        {
            return null;
        }

        var cost = new Dictionary<int, double>();
        var cameBy = new Dictionary<int, (int Edge, Snap? Start)>();
        var queue = new PriorityQueue<int, double>();
        var best = (Cost: double.PositiveInfinity, Start: default(Snap), End: default(Snap), Node: -1);

        foreach (var start in starts)
        {
            var edge = _edges[start.Edge];
            Reach(edge.From, start.Away * OffStreetFactor + edge.Cost(start.Along), start.Edge, start);
            Reach(edge.To, start.Away * OffStreetFactor + edge.Cost(edge.Length - start.Along), start.Edge, start);

            foreach (var end in ends.Where(end => end.Edge == start.Edge))
            {
                var total = (start.Away + end.Away) * OffStreetFactor + edge.Cost(Math.Abs(end.Along - start.Along));
                if (total < best.Cost)
                {
                    best = (total, start, end, -1);
                }
            }
        }

        var endsAt = ends.ToLookup(end => _edges[end.Edge].From).Concat(ends.ToLookup(end => _edges[end.Edge].To))
            .ToLookup(group => group.Key);
        var done = new HashSet<int>();
        while (queue.TryDequeue(out var node, out var soFar) && soFar < best.Cost)
        {
            if (!done.Add(node))
            {
                continue;
            }

            foreach (var end in endsAt[node].SelectMany(group => group))
            {
                var edge = _edges[end.Edge];
                var total = soFar + end.Away * OffStreetFactor + edge.Cost(edge.From == node ? end.Along : edge.Length - end.Along);
                if (total < best.Cost)
                {
                    best = (total, null, end, node);
                }
            }

            foreach (var index in _edgesAt[node])
            {
                var edge = _edges[index];
                Reach(edge.From == node ? edge.To : edge.From, soFar + edge.Cost(edge.Length), index, null);
            }
        }

        if (best.End is null)
        {
            return null;
        }

        return best.Node < 0
            ? WithoutRepeats(Piece(best.End.Edge, best.Start!.Along, best.End.Along))
            : WithoutRepeats(PathTo(best.Node, best.End));

        void Reach(int node, double total, int edge, Snap? start)
        {
            if (!cost.TryGetValue(node, out var known) || total < known)
            {
                cost[node] = total;
                cameBy[node] = (edge, start);
                queue.Enqueue(node, total);
            }
        }

        List<WalkPoint> PathTo(int node, Snap end)
        {
            var last = _edges[end.Edge];
            var pieces = new List<List<WalkPoint>> { Piece(end.Edge, last.From == node ? 0 : last.Length, end.Along) };
            while (true)
            {
                var (index, start) = cameBy[node];
                var edge = _edges[index];
                var along = edge.To == node ? edge.Length : 0;
                if (start is not null)
                {
                    pieces.Add(Piece(index, start.Along, along));
                    pieces.Reverse();
                    return pieces.SelectMany(piece => piece).ToList();
                }

                pieces.Add(Piece(index, edge.Length - along, along));
                node = edge.To == node ? edge.From : edge.To;
            }
        }
    }

    /// <summary>How long the walks from one position to several places are; quicker than finding every walk.</summary>
    /// <returns>Meters for every place, including the steps beside the street; null where <see cref="Walk"/> finds nothing.</returns>
    public IReadOnlyList<double?> MetersTo(double latitude, double longitude, IReadOnlyList<PoiDto> places)
    {
        var starts = SnapsNear(latitude, longitude);
        var best = new (double Cost, double Meters)?[places.Count];
        var ends = places.SelectMany((place, i) => SnapsNear(place.Latitude, place.Longitude).Select(snap => (Place: i, Snap: snap))).ToList();
        var endsAt = ends.SelectMany(end => new[] { (Node: _edges[end.Snap.Edge].From, end), (Node: _edges[end.Snap.Edge].To, end) })
            .ToLookup(item => item.Node, item => item.end);
        var open = ends.Select(end => end.Place).Distinct().Count();
        var known = new Dictionary<int, double>();
        var queue = new PriorityQueue<(int Node, double Meters), double>();

        foreach (var start in starts)
        {
            var edge = _edges[start.Edge];
            Reach(edge.From, start.Away * OffStreetFactor + edge.Cost(start.Along), start.Away + start.Along);
            Reach(edge.To, start.Away * OffStreetFactor + edge.Cost(edge.Length - start.Along), start.Away + edge.Length - start.Along);
            foreach (var (place, end) in ends.Where(end => end.Snap.Edge == start.Edge))
            {
                var along = Math.Abs(end.Along - start.Along);
                Arrive(place, (start.Away + end.Away) * OffStreetFactor + edge.Cost(along), start.Away + end.Away + along);
            }
        }

        var done = new HashSet<int>();
        while (queue.TryDequeue(out var item, out var cost))
        {
            if (!done.Add(item.Node))
            {
                continue;
            }

            if (best.Count(found => found?.Cost <= cost) == open)
            {
                break;
            }

            foreach (var (place, end) in endsAt[item.Node])
            {
                var edge = _edges[end.Edge];
                var along = edge.From == item.Node ? end.Along : edge.Length - end.Along;
                Arrive(place, cost + end.Away * OffStreetFactor + edge.Cost(along), item.Meters + end.Away + along);
            }

            foreach (var index in _edgesAt[item.Node])
            {
                var edge = _edges[index];
                Reach(edge.From == item.Node ? edge.To : edge.From, cost + edge.Cost(edge.Length), item.Meters + edge.Length);
            }
        }

        return best.Select(found => found?.Meters).ToList();

        void Reach(int node, double cost, double meters)
        {
            if (!known.TryGetValue(node, out var before) || cost < before)
            {
                known[node] = cost;
                queue.Enqueue((node, meters), cost);
            }
        }

        void Arrive(int place, double cost, double meters)
        {
            if (best[place] is not { } found || cost < found.Cost)
            {
                best[place] = (cost, meters);
            }
        }
    }

    /// <summary>The part of an edge between two distances from its start, in either direction.</summary>
    private List<WalkPoint> Piece(int index, double from, double to)
    {
        var edge = _edges[index];
        var (low, high) = (Math.Min(from, to), Math.Max(from, to));
        var points = new List<(double Along, double Latitude, double Longitude)> { At(low) };
        for (var i = 0; i < edge.Points.Length; i++)
        {
            if (edge.Meters[i] > low && edge.Meters[i] < high)
            {
                points.Add((edge.Meters[i], edge.Points[i].Latitude, edge.Points[i].Longitude));
            }
        }

        points.Add(At(high));
        if (from > to)
        {
            points.Reverse();
        }

        return points.Select(point => new WalkPoint(
            point.Latitude, point.Longitude, edge.Street,
            (point.Along <= 0 && _edgesAt[edge.From].Count > 2) || (point.Along >= edge.Length && _edgesAt[edge.To].Count > 2),
            edge.Kind == RoundaboutKind)).ToList();

        (double, double, double) At(double along)
        {
            var i = 1;
            while (i < edge.Points.Length - 1 && edge.Meters[i] < along)
            {
                i++;
            }

            var step = edge.Meters[i] - edge.Meters[i - 1];
            var share = step == 0 ? 0 : (along - edge.Meters[i - 1]) / step;
            var (a, b) = (edge.Points[i - 1], edge.Points[i]);
            return (along, a.Latitude + (b.Latitude - a.Latitude) * share, a.Longitude + (b.Longitude - a.Longitude) * share);
        }
    }

    /// <summary>Two edges meet in one point; the second one says where the walk goes on.</summary>
    private static List<WalkPoint> WithoutRepeats(List<WalkPoint> points)
    {
        var result = new List<WalkPoint>();
        foreach (var point in points)
        {
            if (result.Count > 0 && GeoDistance.Meters(result[^1].Latitude, result[^1].Longitude, point.Latitude, point.Longitude) < 0.5)
            {
                result[^1] = point with { IsJunction = point.IsJunction || result[^1].IsJunction };
            }
            else
            {
                result.Add(point);
            }
        }

        return result;
    }

    private List<Snap> SnapsNear(double latitude, double longitude)
    {
        var (row, column) = CellOf(latitude, longitude);
        var snaps = Enumerable.Range(row - 1, 3)
            .SelectMany(r => Enumerable.Range(column - 1, 3).Select(c => (r, c)))
            .SelectMany(cell => _cells.GetValueOrDefault(cell) ?? [])
            .Distinct()
            .Select(index => SnapTo(index, latitude, longitude))
            .Where(snap => snap.Away <= FarthestStreetMeters)
            .ToList();
        var nearest = snaps.Count == 0 ? 0 : snaps.Min(snap => snap.Away);
        return snaps.Where(snap => snap.Away <= nearest + SnapMarginMeters).ToList();
    }

    private Snap SnapTo(int index, double latitude, double longitude)
    {
        var edge = _edges[index];
        var best = new Snap(index, 0, double.PositiveInfinity, 0, 0);
        for (var i = 1; i < edge.Points.Length; i++)
        {
            var (a, b) = (edge.Points[i - 1], edge.Points[i]);
            var (share, lat, lng) = Nearest(a.Latitude, a.Longitude, b.Latitude, b.Longitude, latitude, longitude);
            var away = GeoDistance.Meters(latitude, longitude, lat, lng);
            if (away < best.Away)
            {
                best = new Snap(index, edge.Meters[i - 1] + share * (edge.Meters[i] - edge.Meters[i - 1]), away, lat, lng);
            }
        }

        return best;
    }

    /// <summary>The point of the line from a to b that is nearest to a position, and how far along the line it is, from 0 to 1.</summary>
    internal static (double Share, double Latitude, double Longitude) Nearest(
        double latitudeA, double longitudeA, double latitudeB, double longitudeB, double latitude, double longitude)
    {
        var scale = Math.Cos(latitude * Math.PI / 180);
        var (x, y) = ((longitudeB - longitudeA) * scale, latitudeB - latitudeA);
        var square = x * x + y * y;
        var share = square == 0
            ? 0
            : Math.Clamp(((longitude - longitudeA) * scale * x + (latitude - latitudeA) * y) / square, 0, 1);
        return (share, latitudeA + y * share, longitudeA + (longitudeB - longitudeA) * share);
    }

    private static double Meters((double Latitude, double Longitude) a, (double Latitude, double Longitude) b) =>
        GeoDistance.Meters(a.Latitude, a.Longitude, b.Latitude, b.Longitude);

    private static (int Row, int Column) CellOf(double latitude, double longitude) =>
        ((int)Math.Floor(latitude / CellDegrees), (int)Math.Floor(longitude / CellDegrees));

    private static IEnumerable<(int, int)> CellsOf(((double Latitude, double Longitude) A, (double Latitude, double Longitude) B) line)
    {
        var (a, b) = (CellOf(line.A.Latitude, line.A.Longitude), CellOf(line.B.Latitude, line.B.Longitude));
        for (var row = Math.Min(a.Row, b.Row); row <= Math.Max(a.Row, b.Row); row++)
        {
            for (var column = Math.Min(a.Column, b.Column); column <= Math.Max(a.Column, b.Column); column++)
            {
                yield return (row, column);
            }
        }
    }
}
