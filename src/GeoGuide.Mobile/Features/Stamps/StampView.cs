using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;

namespace GeoGuide.Mobile.Features.Stamps;

/// <summary>Shows one stamp.</summary>
public sealed class StampView : SKCanvasView
{
    public static readonly BindableProperty ArtProperty =
        BindableProperty.Create(nameof(Art), typeof(StampArt), typeof(StampView), propertyChanged: Redraw);

    public static readonly BindableProperty DateProperty =
        BindableProperty.Create(nameof(Date), typeof(string), typeof(StampView), propertyChanged: Redraw);

    /// <summary>The phone's own font may lack Vietnamese letters.</summary>
    private static readonly Task<SKTypeface> Font = LoadFontAsync();

    public StampView()
    {
        _ = RedrawWithFontAsync();
    }

    public StampArt? Art
    {
        get => (StampArt?)GetValue(ArtProperty);
        set => SetValue(ArtProperty, value);
    }

    /// <summary>The day the stamp was earned; null while it is not.</summary>
    public string? Date
    {
        get => (string?)GetValue(DateProperty);
        set => SetValue(DateProperty, value);
    }

    protected override void OnPaintSurface(SKPaintSurfaceEventArgs e)
    {
        base.OnPaintSurface(e);
        e.Surface.Canvas.Clear();
        if (Art is not null && Font.IsCompletedSuccessfully)
        {
            StampPainter.Draw(e.Surface.Canvas, e.Info.Width, e.Info.Height, Art, Date, Font.Result);
        }
    }

    private static void Redraw(BindableObject view, object? oldValue, object? newValue) => ((StampView)view).InvalidateSurface();

    private async Task RedrawWithFontAsync()
    {
        await Font;
        InvalidateSurface();
    }

    private static async Task<SKTypeface> LoadFontAsync()
    {
        try
        {
            await using var file = await FileSystem.OpenAppPackageFileAsync("BarlowCondensed-Bold.ttf");
            using var copy = new MemoryStream();
            await file.CopyToAsync(copy);
            return SKTypeface.FromData(SKData.CreateCopy(copy.ToArray())) ?? SKTypeface.Default;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GeoGuide cannot load the font of the stamps: {ex.Message}");
            return SKTypeface.Default;
        }
    }
}
