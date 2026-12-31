using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;

namespace GeoGuide.Mobile.Controls;

/// <summary>
/// Darkens a photo or drawing where several lines cover more than the lower half.
/// It is drawn here, because on the iPhone the gradient of a BoxView can be missing in a list item that was added later.
/// </summary>
public sealed class TallPhotoShade : SKCanvasView
{
    private static readonly SKColor[] Colors = [new(0x000D2340), new(0xC00D2340), new(0xFF0D2340)];
    private static readonly float[] Offsets = [0.1f, 0.5f, 1];

    public TallPhotoShade() => InputTransparent = true;

    protected override void OnPaintSurface(SKPaintSurfaceEventArgs e)
    {
        base.OnPaintSurface(e);
        e.Surface.Canvas.Clear();
        using var paint = new SKPaint();
        using var shade = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(0, e.Info.Height), Colors, Offsets, SKShaderTileMode.Clamp);
        paint.Shader = shade;
        e.Surface.Canvas.DrawRect(0, 0, e.Info.Width, e.Info.Height, paint);
    }
}
