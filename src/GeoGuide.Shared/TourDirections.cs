namespace GeoGuide.Shared;

public enum TourCueKind
{
    /// <summary>Where the next stop is.</summary>
    Next,

    /// <summary>The visitor has to turn into another street now.</summary>
    Turn,

    /// <summary>The visitor is almost there.</summary>
    Near,

    /// <summary>The visitor left the way, or is walking away from the stop.</summary>
    Away,

    /// <summary>There is no next stop.</summary>
    Finished
}

/// <summary>The part of the way right in front of the visitor.</summary>
/// <param name="Street">The street to follow; empty when it has no name.</param>
/// <param name="Meters">As far as the turn, or as far as the stop when there is none.</param>
public sealed record WayAhead(string Street, CompassDirection Direction, double Meters, Turn? Turn);

/// <param name="Stop">For Finished, the last stop the visitor was sent to.</param>
/// <param name="Meters">Distance to the stop: along the streets when there is a <paramref name="Way"/>, otherwise in a straight line.</param>
/// <param name="Direction">Where the stop is, in a straight line.</param>
/// <param name="Way">Null when the streets here are not known. For Turn, the way after the turn.</param>
/// <param name="Turn">For Turn, the turn to take now.</param>
/// <param name="Side">For Near, on which side the stop will be, if that is certain.</param>
public sealed record TourCue(
    TourCueKind Kind, PoiDto Stop, double Meters, CompassDirection Direction,
    WayAhead? Way = null, Turn? Turn = null, TurnSide? Side = null);

/// <summary>
/// Leads a visitor on a tour to the next stop, street by street, so that the phone can stay in the pocket.
/// Where the streets are not known it tells the direction and the distance instead.
/// </summary>
public sealed class TourDirections
{
    /// <summary>"Almost there" is said this far outside the radius in which the stop is read.</summary>
    public const double NearMeters = 100;

    /// <summary>Without known streets a short way in the wrong direction is normal.</summary>
    public const double AwayMeters = 120;

    /// <summary>A turn is announced this far ahead: about 20 seconds on foot, enough to hear it out.</summary>
    public const double TurnMeters = 30;

    /// <summary>A visitor farther than this from the way has left it; pavements of wide streets are closer.</summary>
    public const double BesideMeters = 45;

    /// <summary>The visitor is at the end of the way when no more than this is left of it.</summary>
    private const double ArrivedMeters = 20;

    /// <summary>Nobody walks to a stop farther away than this.</summary>
    private const double LongestWalkMeters = 2500;

    /// <summary>A visitor this far past a turn has taken it or missed it.</summary>
    private const double PastTurnMeters = 10;

    private static readonly TimeSpan MinimumPause = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan MinimumPauseOnStreets = TimeSpan.FromSeconds(30);

    /// <summary>Looking for a way that does not exist takes long.</summary>
    private static readonly TimeSpan PauseBeforeNextSearch = TimeSpan.FromSeconds(30);

    /// <summary>One wrong position is not a wrong way.</summary>
    private static readonly TimeSpan CertainlyLost = TimeSpan.FromSeconds(6);

    private PoiDto? _stop;
    private bool _saidNext;
    private bool _saidNear;
    private DateTimeOffset _saidAt;
    private double _closest;

    private DateTimeOffset _searchedAt;
    private double _at;
    private double _furthest;
    private double _reached;
    private int _turnsSaid;
    private DateTimeOffset? _lostSince;
    private bool _isNewWay;
    private bool _wasThereAlready;

    /// <summary>Null until the streets are loaded.</summary>
    public StreetMap? Streets { get; set; }

    /// <summary>The way to the next stop; null when the streets here are not known.</summary>
    public WalkRoute? Route { get; private set; }

    /// <summary>Along the streets; null without a way.</summary>
    public double? MetersToStop => Route?.Length - _at;

    /// <summary>The next stop, once the visitor has walked to the end of the way.</summary>
    public Guid? ArrivedAt => _wasThereAlready || (_lostSince is null && MetersToStop <= ArrivedMeters) ? _stop?.Id : null;

    /// <summary>
    /// False for another place right before the next stop. Stops can be close together,
    /// and the visitor was just told the name of the one that comes now.
    /// </summary>
    public bool MayTellAbout(PoiDto poi) => poi.Id == _stop?.Id || !(ArrivedAt is not null || MetersToStop <= NearMeters);

    /// <summary>The way still to walk; empty without a way.</summary>
    public IReadOnlyList<(double Latitude, double Longitude)> Remaining => Route?.From(_at) ?? [];

    /// <summary>What to do next on the way; null without a way.</summary>
    public WayAhead? Ahead => Route is null ? null : AheadOf(_at);

    /// <summary>
    /// Call with every position. Returns what to say now, or null.
    /// </summary>
    /// <param name="next">The next stop; null when the tour is finished.</param>
    /// <param name="canSpeak">False while something else is read aloud or the visitor wants silence. The way is still followed.</param>
    public TourCue? Update(
        PoiDto? next, double latitude, double longitude, double? accuracyMeters, DateTimeOffset now, bool canSpeak = true)
    {
        if (next is null)
        {
            Route = null;
            _wasThereAlready = false;
            if (_stop is null || !canSpeak)
            {
                return null;
            }

            var last = _stop;
            _stop = null;
            return new TourCue(TourCueKind.Finished, last, 0, CompassDirection.North);
        }

        if (accuracyMeters > AutoPlayRule.WorstUsableAccuracyMeters)
        {
            return null;
        }

        var meters = GeoDistance.Meters(latitude, longitude, next.Latitude, next.Longitude);
        if (_stop?.Id != next.Id)
        {
            _stop = next;
            _saidNext = false;
            _closest = meters;
            FindWay();
            _saidNear = IsNear();
        }
        else if (Route is null)
        {
            // The streets were loaded after the tour began, or the visitor has come close enough to walk.
            if (now - _searchedAt >= PauseBeforeNextSearch)
            {
                FindWay();
                _saidNext &= Route is null;
            }
        }
        else
        {
            Follow();
        }

        // At the stop itself its introduction starts in a moment.
        if (!canSpeak || meters <= next.TriggerRadiusMeters || ArrivedAt is not null)
        {
            return null;
        }

        if (!_saidNext)
        {
            return Say(TourCueKind.Next);
        }

        if (Route is not null)
        {
            if (_isNewWay)
            {
                return now - _saidAt >= MinimumPauseOnStreets ? Say(TourCueKind.Away) : null;
            }

            if (NextTurn() is { } turn && turn.AtMeters - _at <= TurnMeters)
            {
                return SayTurn(turn);
            }
        }

        if (!_saidNear && IsNear())
        {
            return Say(TourCueKind.Near);
        }

        _closest = Math.Min(_closest, meters);
        return Route is null && meters - _closest > AwayMeters && now - _saidAt >= MinimumPause ? Say(TourCueKind.Away) : null;

        // Around the corner is not near yet.
        bool IsNear() => Route is null
            ? meters <= next.TriggerRadiusMeters + NearMeters
            : NextTurn() is null && _reached - _at <= NearMeters
                && (_turnsSaid == 0 || _at > Route.Turns[_turnsSaid - 1].EndMeters + PastTurnMeters);

        void FindWay()
        {
            _searchedAt = now;
            var points = meters > LongestWalkMeters ? null : Streets?.Walk(latitude, longitude, next.Latitude, next.Longitude);
            Route = points is { Count: > 1 } ? new WalkRoute(points) : null;
            _wasThereAlready = points is { Count: <= 1 };
            _at = _furthest = 0;
            _turnsSaid = 0;
            _lostSince = null;
            _reached = Route is null ? 0 : MetersUntilStop(Route, next);
        }

        void Follow()
        {
            var (at, beside) = Route!.Locate(latitude, longitude, _at - 40, _at + 120);
            if (beside > BesideMeters)
            {
                (at, beside) = Route.Locate(latitude, longitude);
            }

            var isLost = beside > BesideMeters + Math.Min(accuracyMeters ?? 0, 30) || at < _furthest - BesideMeters;
            if (!isLost)
            {
                _lostSince = null;
                _at = at;
                _furthest = Math.Max(_furthest, at);
                while (NextTurn() is { } turn && at > turn.EndMeters + PastTurnMeters)
                {
                    _turnsSaid++;
                }

                return;
            }

            _lostSince ??= now;
            if (now - _lostSince >= CertainlyLost)
            {
                FindWay();
                _isNewWay = _saidNext;
            }
        }

        TourCue Say(TourCueKind kind)
        {
            _saidAt = now;
            _closest = meters;
            _saidNext = true;
            _saidNear |= kind == TourCueKind.Near;
            _isNewWay = false;
            var way = Ahead;
            if (way?.Turn is { } turn && turn.AtMeters - _at <= TurnMeters)
            {
                // The visitor stands at the corner already, so the way begins behind it.
                _turnsSaid++;
                way = AheadOf(turn.EndMeters);
            }

            return new TourCue(
                kind, next, Route is null ? meters : Math.Max(Route.Length - _at, meters),
                Compass.Direction(latitude, longitude, next.Latitude, next.Longitude),
                way,
                Side: kind == TourCueKind.Near ? Route?.SideAtEnd(next.Latitude, next.Longitude) : null);
        }

        TourCue SayTurn(Turn turn)
        {
            _saidAt = now;
            _turnsSaid++;
            var way = AheadOf(turn.EndMeters);
            if (way.Turn is not null && way.Meters <= 2 * TurnMeters)
            {
                _turnsSaid++; // said together with this one
            }

            return new TourCue(
                TourCueKind.Turn, next, Route!.Length - _at,
                Compass.Direction(latitude, longitude, next.Latitude, next.Longitude), way, turn);
        }
    }

    /// <summary>What to tell a visitor who did not hear the last direction, from where the visitor is now. Null without a way.</summary>
    public TourCue? Again()
    {
        if (_stop is null || Ahead is not { } way)
        {
            return null;
        }

        var meters = Route!.Length - _at;
        return way.Turn is { } turn && way.Meters <= TurnMeters
            ? new TourCue(TourCueKind.Turn, _stop, meters, way.Direction, AheadOf(turn.EndMeters), turn)
            : new TourCue(TourCueKind.Next, _stop, meters, way.Direction, way);
    }

    /// <summary>Call when the visitor starts or ends a tour.</summary>
    public void Reset()
    {
        _stop = null;
        Route = null;
        _wasThereAlready = false;
    }

    /// <summary>The first turn not yet said; turns next to the stop do not matter, because it is read before.</summary>
    private Turn? NextTurn() =>
        Route!.Turns.ElementAtOrDefault(_turnsSaid) is { } turn && turn.AtMeters < _reached ? turn : null;

    private WayAhead AheadOf(double meters)
    {
        var turn = Route!.Turns.FirstOrDefault(turn => turn.AtMeters > meters && turn.AtMeters < _reached);
        return new WayAhead(Route.StreetAfter(meters), Route.DirectionAt(meters), (turn?.AtMeters ?? Route.Length) - meters, turn);
    }

    /// <summary>How far along the way the stop starts to be read.</summary>
    private static double MetersUntilStop(WalkRoute route, PoiDto stop)
    {
        for (var meters = 0.0; meters < route.Length; meters += 5)
        {
            var (latitude, longitude) = route.At(meters);
            if (GeoDistance.Meters(latitude, longitude, stop.Latitude, stop.Longitude) <= stop.TriggerRadiusMeters)
            {
                return meters;
            }
        }

        return route.Length;
    }
}
