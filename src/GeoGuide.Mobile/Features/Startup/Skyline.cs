using GeoGuide.Mobile.Features.Places;
using GeoGuide.Mobile.Features.Stamps;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;

namespace GeoGuide.Mobile.Features.Startup;

/// <summary>The six landmarks of the centre side by side, for the first screen.</summary>
public sealed class Skyline : SKCanvasView
{
    protected override void OnPaintSurface(SKPaintSurfaceEventArgs e)
    {
        base.OnPaintSurface(e);
        e.Surface.Canvas.Clear();
        CoverPainter.DrawSkyline(e.Surface.Canvas, e.Info.Width, e.Info.Height, StampPictures.Skyline);
    }
}
