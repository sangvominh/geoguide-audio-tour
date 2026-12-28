using GeoGuide.Mobile.Features.Stamps;
using GeoGuide.Shared;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;

namespace GeoGuide.Mobile.Features.Places;

/// <summary>The picture behind the name of a place: its drawing, in the same color as its stamp.</summary>
public sealed class PlaceCover : SKCanvasView
{
    public static readonly BindableProperty PlaceProperty = BindableProperty.Create(
        nameof(Place), typeof(PoiDto), typeof(PlaceCover),
        propertyChanged: (view, _, _) => ((PlaceCover)view).InvalidateSurface());

    public PoiDto? Place
    {
        get => (PoiDto?)GetValue(PlaceProperty);
        set => SetValue(PlaceProperty, value);
    }

    protected override void OnPaintSurface(SKPaintSurfaceEventArgs e)
    {
        base.OnPaintSurface(e);
        e.Surface.Canvas.Clear();
        if (Place is { } place)
        {
            CoverPainter.Draw(e.Surface.Canvas, e.Info.Width, e.Info.Height, StampPictures.For(place.Id, place.Name, place.CategoryLabel));
        }
    }
}
