using BruTile.Cache;
using GeoGuide.Mobile.Controls;
using GeoGuide.Mobile.Features.Stamps;
using GeoGuide.Shared;
using Mapsui;
using Mapsui.Extensions;
using Mapsui.Layers;
using Mapsui.Nts;
using Mapsui.Projections;
using Mapsui.Styles;
using Mapsui.UI.Maui;
using NetTopologySuite.Geometries;
using Brush = Mapsui.Styles.Brush;
using Color = Mapsui.Styles.Color;

namespace GeoGuide.Mobile.Features.Map;

/// <summary>Draws the places and the visitor on an OpenStreetMap map.</summary>
public sealed class PoiMap
{
    private const int StreetZoom = 16;

    /// <summary>In points. A map this close to where the visitor was a moment ago was not moved by hand.</summary>
    private const double FollowPoints = 60;

    /// <summary>Between the market and the cathedral; shown until the places or the visitor are known.</summary>
    private const double CityLatitude = 10.7765, CityLongitude = 106.6995;

    // Brand, Accent and Heard of Resources/Styles/Colors.xaml, and the usual blue dot for the visitor.
    private const string PlaceColor = "#0D2340";
    private const string PlayingColor = "#C2410C";
    private const string HeardColor = "#F2B632";
    private const string VisitorColor = "#1A73E8";

    private readonly MapControl _control;
    private readonly View _panel;
    private MPoint? _visitorAt;
    private readonly MemoryLayer _places = new() { Name = "Places", Style = null };
    private readonly MemoryLayer _playing = new() { Name = "Playing", Style = null };
    private readonly MemoryLayer _visitor = new() { Name = "Visitor", Style = VisitorDot() };
    private readonly MemoryLayer _route = new() { Name = "Route", Style = Line(5, 0.4f) };
    private readonly MemoryLayer _way = new() { Name = "Way", Style = Line(7, 1) };
    private List<Guid> _stops = [];
    private HashSet<Guid> _heard = [];

    public event EventHandler<PoiDto>? PlaceTapped;

    /// <param name="panel">Covers the upper part of the map while it is visible.</param>
    public PoiMap(MapControl control, View panel)
    {
        Mapsui.Widgets.InfoWidgets.LoggingWidget.ShowLoggingInMap = Mapsui.Widgets.ActiveMode.No;

        _control = control;
        _panel = panel;
        _control.Map.BackColor = Color.FromString("#E9EDF2"); // while the map picture loads, or without internet

        // Streets seen before are drawn at once, also without a network. OpenStreetMap asks apps to keep them.
        Mapsui.Tiling.OpenStreetMap.DefaultCache ??= new FileCache(Path.Combine(FileSystem.CacheDirectory, "map"), "png", TimeSpan.FromDays(30));
        _control.Map.Layers.Add(Mapsui.Tiling.OpenStreetMap.CreateTileLayer("GeoGuide-Android"));
        _control.Map.Layers.First().Opacity = 0.75; // paler, so that the places stand out
        _control.Map.Layers.Add(_route);
        _control.Map.Layers.Add(_way);
        _control.Map.Layers.Add(_visitor);
        _control.Map.Layers.Add(_places);
        _control.Map.Layers.Add(_playing);
        CenterOn(CityLatitude, CityLongitude);
        _control.Info += (_, e) =>
        {
            if (e.GetMapInfo([_playing, _places]).Feature?.Data is PoiDto poi)
            {
                e.Handled = true;
                PlaceTapped?.Invoke(this, poi);
            }
        };
    }

    /// <param name="chosenId">The place whose card is in the middle of the screen.</param>
    public void ShowPlaces(IReadOnlyList<PoiListItem> items, Guid? playingId, Guid? chosenId)
    {
        // The two pins with a name are drawn last, on top of the others.
        _heard = items.Where(item => item.HasStories && item.IsAllHeard).Select(item => item.Poi.Id).ToHashSet();
        var places = items.Select(item => item.Poi).ToLookup(poi => poi.Id == playingId || poi.Id == chosenId);
        _places.Features = places[false].Select(poi => Place(poi, Pin(poi, PlaceColor, 1), NumberInPin(poi, PlaceColor, 1))).ToList();
        _playing.Features = places[true]
            .OrderBy(poi => poi.Id == playingId)
            .Select(poi => (Poi: poi, Color: poi.Id == playingId ? PlayingColor : PlaceColor))
            .Select(pin => Place(pin.Poi, Pin(pin.Poi, pin.Color, 1.4), NumberInPin(pin.Poi, pin.Color, 1.4), NameBelowPin(pin.Poi.Name, pin.Color)))
            .ToList();
        _places.DataHasChanged();
        _playing.DataHasChanged();
    }

    /// <summary>Joins the stops of a tour with a line; ShowPlaces then puts their numbers in the pins. An empty list removes both.</summary>
    /// <param name="streets">Draws the line along the streets it knows; null for straight lines.</param>
    public void ShowRoute(IReadOnlyList<PoiDto> stops, StreetMap? streets)
    {
        Draw(_route, stops
            .Zip(stops.Skip(1), (from, to) => streets?.Walk(from.Latitude, from.Longitude, to.Latitude, to.Longitude) is { } walk
                ? walk.Select(point => (point.Latitude, point.Longitude))
                : [(from.Latitude, from.Longitude), (to.Latitude, to.Longitude)])
            .ToList());
        _stops = stops.Select(stop => stop.Id).ToList();
    }

    /// <summary>The way in front of the visitor. An empty list removes it.</summary>
    public void ShowWay(IReadOnlyList<(double Latitude, double Longitude)> points) => Draw(_way, [points]);

    private static void Draw(MemoryLayer layer, IReadOnlyList<IEnumerable<(double Latitude, double Longitude)>> lines)
    {
        layer.Features = lines
            .Select(line => line.Select(point => ToMap(point.Latitude, point.Longitude)).Select(point => new Coordinate(point.X, point.Y)).ToArray())
            .Where(line => line.Length > 1)
            .Select(line => new GeometryFeature(new LineString(line)))
            .ToList();
        layer.DataHasChanged();
    }

    private static VectorStyle Line(double width, float opacity) => new()
    {
        Line = new Pen(Color.FromString(VisitorColor), width) { PenStrokeCap = PenStrokeCap.Round, StrokeJoin = StrokeJoin.Round },
        Opacity = opacity
    };

    /// <summary>Shows all these places at once.</summary>
    public void ZoomTo(IReadOnlyList<PoiDto> pois)
    {
        var points = pois.Select(poi => ToMap(poi.Latitude, poi.Longitude)).ToList();
        var box = new MRect(points.Min(p => p.X), points.Min(p => p.Y), points.Max(p => p.X), points.Max(p => p.Y));
        box = box.Grow(Math.Max(box.Width, box.Height) * 0.3 + 100);

        // The panel of the tour covers the top third of the map.
        _control.Map.Navigator.ZoomToBox(new MRect(box.MinX, box.MinY, box.MaxX, box.MaxY + box.Height * 0.5));
    }

    /// <summary>The map moves along with the visitor, unless it was moved to look at something else.</summary>
    public void ShowVisitor(double latitude, double longitude)
    {
        var before = _visitorAt;
        _visitorAt = ToMap(latitude, longitude);
        _visitor.Features = [new PointFeature(_visitorAt)];
        _visitor.DataHasChanged();

        var view = _control.Map.Navigator.Viewport;
        if (before is not null && new MPoint(view.CenterX, view.CenterY).Distance(BelowPanel(before, view.Resolution)) < FollowPoints * view.Resolution)
        {
            MoveTo(latitude, longitude);
        }
    }

    public void HideVisitor()
    {
        _visitorAt = null;
        _visitor.Features = [];
        _visitor.DataHasChanged();
    }

    public void CenterOn(double latitude, double longitude)
    {
        var navigator = _control.Map.Navigator;
        var resolution = navigator.Resolutions[StreetZoom];
        navigator.CenterOnAndZoomTo(BelowPanel(ToMap(latitude, longitude), resolution), resolution);
    }

    /// <summary>Slides to a place without changing the zoom.</summary>
    public void MoveTo(double latitude, double longitude)
    {
        var navigator = _control.Map.Navigator;
        navigator.CenterOn(BelowPanel(ToMap(latitude, longitude), navigator.Viewport.Resolution), Motion.IsReduced ? -1 : Motion.Appear);
    }

    /// <summary>The middle of the map that puts this point in the middle of the part not covered by the panel.</summary>
    private MPoint BelowPanel(MPoint point, double resolution)
    {
        var covered = _panel.IsVisible && _panel.Height > 0 ? _panel.Height + _panel.Margin.VerticalThickness : 0;
        return new MPoint(point.X, point.Y + Math.Min(covered, _control.Height / 2) / 2 * resolution);
    }

    private static MPoint ToMap(double latitude, double longitude) =>
        SphericalMercator.FromLonLat(longitude, latitude).ToMPoint();

    private static IFeature Place(PoiDto poi, params IStyle[] styles)
    {
        var feature = new PointFeature(ToMap(poi.Latitude, poi.Longitude)) { Data = poi };
        foreach (var style in styles)
        {
            feature.Styles.Add(style);
        }

        return feature;
    }

    /// <summary>A map pin whose tip is at the place. Its edge is yellow once all its stories are heard. It shows the picture of the place, or on a tour leaves room for a number.</summary>
    private ImageStyle Pin(PoiDto poi, string color, double scale) => new()
    {
        Image = new Mapsui.Styles.Image
        {
            Source = "svg-content://<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"36\" height=\"46\" viewBox=\"0 0 36 46\">"
                + $"<path d=\"M18 2C9 2 2 9 2 18c0 11 16 26 16 26s16-15 16-26C34 9 27 2 18 2z\" fill=\"{color}\" stroke=\"{(_heard.Contains(poi.Id) ? HeardColor : "#FFFFFF")}\" stroke-width=\"3\"/>"
                + "<circle cx=\"18\" cy=\"18\" r=\"12\" fill=\"#FFFFFF\"/>"
                + (_stops.Contains(poi.Id)
                    ? string.Empty
                    : $"<path transform=\"translate(10 10) scale(0.16)\" d=\"{StampPictures.For(poi.Id, poi.Name, poi.CategoryLabel).Picture}\" fill=\"{color}\" fill-rule=\"evenodd\"/>")
                + "</svg>"
        },
        SymbolScale = scale,
        RelativeOffset = new RelativeOffset(0, 0.5)
    };

    /// <summary>The number of a stop in the white circle of its pin; empty when the place is not on the tour.</summary>
    private LabelStyle NumberInPin(PoiDto poi, string color, double pinScale)
    {
        var index = _stops.IndexOf(poi.Id);
        return new LabelStyle
        {
            Text = $"{index + 1}",
            Enabled = index >= 0,
            Font = new Mapsui.Styles.Font { Size = 13 * pinScale, Bold = true },
            ForeColor = Color.FromString(color),
            BackColor = null,
            Offset = new Offset(0, -28 * pinScale)
        };
    }

    private static LabelStyle NameBelowPin(string name, string color) => new()
    {
        Text = name,
        Font = new Mapsui.Styles.Font { Size = 14, Bold = true },
        ForeColor = Color.White,
        BackColor = new Brush(Color.FromString(color)),
        CornerRounding = 8,
        VerticalAlignment = LabelStyle.VerticalAlignmentEnum.Top,
        Offset = new Offset(0, 6)
    };

    private static StyleCollection VisitorDot()
    {
        var blue = Color.FromString(VisitorColor);
        return new StyleCollection
        {
            Styles =
            {
                new SymbolStyle { SymbolType = SymbolType.Ellipse, Fill = new Brush(new Color(blue.R, blue.G, blue.B, 50)), Outline = null, SymbolScale = 1.8 },
                new SymbolStyle { SymbolType = SymbolType.Ellipse, Fill = new Brush(blue), Outline = new Pen(Color.White, 3), SymbolScale = 0.7 }
            }
        };
    }
}
