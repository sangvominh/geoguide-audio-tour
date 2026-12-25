using GeoGuide.Shared;
using Mapsui;
using Mapsui.Extensions;
using Mapsui.Layers;
using Mapsui.Projections;
using Mapsui.Styles;
using Mapsui.UI.Maui;
using Brush = Mapsui.Styles.Brush;
using Color = Mapsui.Styles.Color;

namespace GeoGuide.Mobile.Features.Map;

/// <summary>Draws the places and the visitor on an OpenStreetMap map.</summary>
public sealed class PoiMap
{
    private const int StreetZoom = 16;

    // Brand and Accent of Resources/Styles/Colors.xaml, and the usual blue dot for the visitor.
    private const string PlaceColor = "#0D2340";
    private const string PlayingColor = "#C2410C";
    private const string VisitorColor = "#1A73E8";

    private readonly MapControl _control;
    private readonly MemoryLayer _places = new() { Name = "Places", Style = null };
    private readonly MemoryLayer _playing = new() { Name = "Playing", Style = null };
    private readonly MemoryLayer _visitor = new() { Name = "Visitor", Style = VisitorDot() };

    public event EventHandler<PoiDto>? PlaceTapped;

    public PoiMap(MapControl control)
    {
        Mapsui.Widgets.InfoWidgets.LoggingWidget.ShowLoggingInMap = Mapsui.Widgets.ActiveMode.No;

        _control = control;
        _control.Map.Layers.Add(Mapsui.Tiling.OpenStreetMap.CreateTileLayer("GeoGuide-Android"));
        _control.Map.Layers.Add(_visitor);
        _control.Map.Layers.Add(_places);
        _control.Map.Layers.Add(_playing);
        _control.Info += (_, e) =>
        {
            if (e.GetMapInfo([_playing, _places]).Feature?.Data is PoiDto poi)
            {
                e.Handled = true;
                PlaceTapped?.Invoke(this, poi);
            }
        };
    }

    public void ShowPlaces(IEnumerable<PoiDto> pois, Guid? playingId)
    {
        var places = pois.ToLookup(poi => poi.Id == playingId);
        _places.Features = places[false].Select(poi => Place(poi, Pin(PlaceColor, 0.9))).ToList();
        _playing.Features = places[true].Select(poi => Place(poi, Pin(PlayingColor, 1.3), NameBelowPin(poi.Name))).ToList();
        _places.DataHasChanged();
        _playing.DataHasChanged();
    }

    public void ShowVisitor(double latitude, double longitude)
    {
        _visitor.Features = [new PointFeature(ToMap(latitude, longitude))];
        _visitor.DataHasChanged();
    }

    public void HideVisitor()
    {
        _visitor.Features = [];
        _visitor.DataHasChanged();
    }

    public void CenterOn(double latitude, double longitude)
    {
        var navigator = _control.Map.Navigator;
        navigator.CenterOnAndZoomTo(ToMap(latitude, longitude), navigator.Resolutions[StreetZoom]);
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

    /// <summary>A map pin whose tip is at the place.</summary>
    private static ImageStyle Pin(string color, double scale) => new()
    {
        Image = new Mapsui.Styles.Image
        {
            Source = "svg-content://<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"36\" height=\"46\" viewBox=\"0 0 36 46\">"
                + $"<path d=\"M18 2C9 2 2 9 2 18c0 11 16 26 16 26s16-15 16-26C34 9 27 2 18 2z\" fill=\"{color}\" stroke=\"#FFFFFF\" stroke-width=\"3\"/>"
                + "<circle cx=\"18\" cy=\"18\" r=\"6\" fill=\"#FFFFFF\"/></svg>"
        },
        SymbolScale = scale,
        RelativeOffset = new RelativeOffset(0, 0.5)
    };

    private static LabelStyle NameBelowPin(string name) => new()
    {
        Text = name,
        Font = new Mapsui.Styles.Font { Size = 14, Bold = true },
        ForeColor = Color.White,
        BackColor = new Brush(Color.FromString(PlayingColor)),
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
