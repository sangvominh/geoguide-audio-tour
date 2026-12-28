using GeoGuide.Mobile.Features.Stamps;
using SkiaSharp;

namespace GeoGuide.Mobile.Features.Places;

/// <summary>
/// Draws the outline of a place like cut paper in the color of its stamp. Used where there is no photo:
/// clearly a drawing, so nobody takes it for a picture of the real place.
/// </summary>
public static class CoverPainter
{
    private static readonly SKColor Night = SKColor.Parse("#0D2340");

    public static void Draw(SKCanvas canvas, float width, float height, StampArt art)
    {
        using var ground = new SKPaint();
        using var sky = SKShader.CreateLinearGradient(
            new SKPoint(0, 0), new SKPoint(0, height), [Mix(art.Ink, SKColors.White, 0.12f), Mix(art.Ink, Night, 0.55f)], SKShaderTileMode.Clamp);
        ground.Shader = sky;
        canvas.DrawRect(0, 0, width, height, ground);

        // To the right and larger than the space for it, because the name stands at the bottom left.
        var size = Math.Min(height * 0.95f, width * 0.62f);
        var left = width - size * 1.02f;
        var top = height * 0.06f;

        using var disc = new SKPaint { Color = Mix(art.Ink, SKColors.White, 0.28f), IsAntialias = true };
        canvas.DrawCircle(left + size / 2, top + size * 0.46f, size * 0.62f, disc);

        DrawPicture(canvas, art.Picture, left, top, size, Mix(art.Ink, SKColors.White, 0.86f));
    }

    /// <summary>These places side by side in front of a rising sun, standing on the bottom edge.</summary>
    public static void DrawSkyline(SKCanvas canvas, float width, float height, IReadOnlyList<StampArt> places)
    {
        // Two rows: the farther one is paler, larger and shifted, so that it shows between the nearer ones.
        var perRow = (places.Count + 1) / 2;
        var size = Math.Min(width / (perRow - 0.4f), height * 0.6f);
        var left = (width - size * (perRow - 0.5f)) / 2 - size * 0.25f;

        using var sun = new SKPaint { Color = SKColor.Parse("#F2B632"), IsAntialias = true };
        canvas.DrawCircle(width * 0.68f, height - size * 1.15f, size * 0.62f, sun);

        using var ground = new SKPaint { Color = Mix(Night, SKColors.White, 0.1f) };
        for (var i = 0; i < places.Count; i++)
        {
            var isFar = i < places.Count - perRow;
            if (i == places.Count - perRow)
            {
                canvas.DrawRect(0, height - size * 0.6f, width, size * 0.6f, ground);
            }

            var column = isFar ? i : i - (places.Count - perRow);
            var x = left + size * (column + (isFar ? 0.5f : 0));
            var color = isFar ? Mix(Night, SKColors.White, 0.3f) : Mix(places[i].Ink, SKColors.White, 0.8f);
            DrawPicture(canvas, places[i].Picture, x, height - size * (isFar ? 1.5f : 0.95f), size * 0.95f, color, hasEdge: true);
        }
    }

    private static void DrawPicture(SKCanvas canvas, string picture, float left, float top, float size, SKColor color, bool hasEdge = false)
    {
        using var paint = new SKPaint { Color = color, IsAntialias = true };
        using var path = SKPath.ParseSvgPathData(picture);
        path.FillType = SKPathFillType.EvenOdd;
        path.Transform(SKMatrix.CreateScale(size / 100, size / 100).PostConcat(SKMatrix.CreateTranslation(left, top)));

        // A dark edge keeps a picture apart from the one behind it.
        using var edge = new SKPaint { Color = Night, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = size * 0.05f, StrokeJoin = SKStrokeJoin.Round };
        if (hasEdge)
        {
            canvas.DrawPath(path, edge);
        }

        canvas.DrawPath(path, paint);
    }

    private static SKColor Mix(SKColor from, SKColor to, float amount) => new(
        (byte)(from.Red + (to.Red - from.Red) * amount),
        (byte)(from.Green + (to.Green - from.Green) * amount),
        (byte)(from.Blue + (to.Blue - from.Blue) * amount));
}
