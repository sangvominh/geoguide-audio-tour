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

    private static readonly Color PlaceColor = Color.FromString("#D64545");
    private static readonly Color PlayingColor = Color.FromString("#F78A44");
    private static readonly Color VisitorColor = Color.FromString("#1A73E8");

    private readonly MapControl _control;
    private readonly MemoryLayer _places = new() { Name = "Places", Style = null };
    private readonly MemoryLayer _visitor = new() { Name = "Visitor", Style = Dot(VisitorColor, 0.7) };

    public event EventHandler<PoiDto>? PlaceTapped;

    public PoiMap(MapControl control)
    {
        Mapsui.Widgets.InfoWidgets.LoggingWidget.ShowLoggingInMap = Mapsui.Widgets.ActiveMode.No;

        _control = control;
        _control.Map.Layers.Add(Mapsui.Tiling.OpenStreetMap.CreateTileLayer("GeoGuide-Android"));
        _control.Map.Layers.Add(_places);
        _control.Map.Layers.Add(_visitor);
        _control.Info += (_, e) =>
        {
            if (e.GetMapInfo([_places]).Feature?.Data is PoiDto poi)
            {
                e.Handled = true;
                PlaceTapped?.Invoke(this, poi);
            }
        };
    }

    public void ShowPlaces(IEnumerable<PoiDto> pois, Guid? playingId)
    {
        _places.Features = pois.Select(poi =>
        {
            var isPlaying = poi.Id == playingId;
            var feature = new PointFeature(ToMap(poi.Latitude, poi.Longitude)) { Data = poi };
            feature.Styles.Add(Dot(isPlaying ? PlayingColor : PlaceColor, isPlaying ? 1.0 : 0.7));
            return (IFeature)feature;
        }).ToList();
        _places.DataHasChanged();
    }

    public void ShowVisitor(double latitude, double longitude)
    {
        _visitor.Features = [new PointFeature(ToMap(latitude, longitude))];
        _visitor.DataHasChanged();
    }

    public void CenterOn(double latitude, double longitude)
    {
        var navigator = _control.Map.Navigator;
        navigator.CenterOnAndZoomTo(ToMap(latitude, longitude), navigator.Resolutions[StreetZoom]);
    }

    private static MPoint ToMap(double latitude, double longitude) =>
        SphericalMercator.FromLonLat(longitude, latitude).ToMPoint();

    private static SymbolStyle Dot(Color color, double scale) => new()
    {
        SymbolType = SymbolType.Ellipse,
        Fill = new Brush(color),
        Outline = new Pen(Color.White, 3),
        SymbolScale = scale
    };
}
