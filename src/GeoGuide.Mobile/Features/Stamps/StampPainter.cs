using SkiaSharp;

namespace GeoGuide.Mobile.Features.Stamps;

/// <summary>What makes a stamp look like no other one.</summary>
/// <param name="Picture">SVG path data on a square of 100 by 100.</param>
public sealed record StampArt(string Name, string Picture, SKColor Ink, StampEdge Edge);

public enum StampEdge
{
    Circle,
    Scalloped,
    Notched
}

/// <summary>Draws a stamp as if pressed on paper: an edge, the name around the picture and the day it was earned.</summary>
public static class StampPainter
{
    private const float Size = 200;
    private const float Center = Size / 2;
    private const float NameRadius = 70;
    private const float DateRadius = 81;

    /// <param name="date">Null for a stamp that is still to be earned, which is drawn as a pale outline.</param>
    public static void Draw(SKCanvas canvas, float width, float height, StampArt art, string? date, SKTypeface font)
    {
        canvas.Clear();
        canvas.Save();

        var scale = Math.Min(width, height) / Size;
        canvas.Translate((width - Size * scale) / 2, (height - Size * scale) / 2);
        canvas.Scale(scale);

        var random = new Random(Seed(art.Name));
        if (date is not null)
        {
            // Nobody presses a stamp perfectly straight.
            canvas.RotateDegrees(random.Next(-9, 10), Center, Center);
            canvas.Translate(Size * 0.02f, Size * 0.02f);
            canvas.Scale(0.96f);
        }

        // The layer lets the worn spots cut through everything drawn on it.
        canvas.SaveLayer();
        var ink = date is null ? new SKColor(0xB4, 0xBE, 0xCB) : art.Ink;
        using var line = new SKPaint { Color = ink, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 5 };
        using var fill = new SKPaint { Color = ink, IsAntialias = true };

        using (var edge = Edge(art.Edge))
        {
            canvas.DrawPath(edge, line);
        }

        line.StrokeWidth = 1.5f;
        canvas.DrawCircle(Center, Center, 58, line);
        DrawPicture(canvas, art.Picture, fill);
        DrawName(canvas, art.Name, fill, font);
        DrawDate(canvas, date, fill, font);

        if (date is not null)
        {
            DrawWear(canvas, random);
        }

        canvas.Restore();
        canvas.Restore();
    }

    private static SKPath Edge(StampEdge edge)
    {
        var path = new SKPath();
        if (edge == StampEdge.Circle)
        {
            path.AddCircle(Center, Center, 94);
            return path;
        }

        const int points = 360;
        for (var i = 0; i < points; i++)
        {
            var angle = i * MathF.Tau / points;
            var wave = edge == StampEdge.Scalloped
                ? MathF.Abs(MathF.Sin(angle * 14)) * 5
                : MathF.Max(-1, MathF.Min(1, MathF.Sin(angle * 24) * 3)) * 2 + 2;
            var point = PointAt(angle, 91 + wave);
            if (i == 0)
            {
                path.MoveTo(point);
            }
            else
            {
                path.LineTo(point);
            }
        }

        path.Close();
        return path;
    }

    private static void DrawPicture(SKCanvas canvas, string picture, SKPaint fill)
    {
        const float size = 78;
        using var path = SKPath.ParseSvgPathData(picture);
        path.FillType = SKPathFillType.EvenOdd;
        path.Transform(SKMatrix.CreateScale(size / 100, size / 100).PostConcat(SKMatrix.CreateTranslation(Center - size / 2, Center - size / 2)));
        canvas.DrawPath(path, fill);
    }

    private static void DrawName(SKCanvas canvas, string name, SKPaint fill, SKTypeface font)
    {
        const float widest = 232;
        var text = name.ToUpperInvariant();
        using var letters = new SKFont(font, 18);
        letters.Size = Math.Min(18, 18 * widest * (MathF.PI / 180) * NameRadius / letters.MeasureText(text));

        // The baseline runs over the top of the circle, from left to right.
        var degrees = letters.MeasureText(text) / NameRadius * (180 / MathF.PI);
        using var arc = new SKPath();
        arc.AddArc(CircleBox(NameRadius), 270 - degrees / 2, degrees + 4);
        canvas.DrawTextOnPath(text, arc, 0, 0, SKTextAlign.Left, letters, fill);
    }

    private static void DrawDate(SKCanvas canvas, string? date, SKPaint fill, SKTypeface font)
    {
        if (date is null)
        {
            return;
        }

        using var letters = new SKFont(font, 14);
        var degrees = letters.MeasureText(date) / DateRadius * (180 / MathF.PI);
        using var arc = new SKPath();
        arc.AddArc(CircleBox(DateRadius), 90 + degrees / 2, -degrees - 4);
        canvas.DrawTextOnPath(date, arc, 0, 0, SKTextAlign.Left, letters, fill);
    }

    private static void DrawWear(SKCanvas canvas, Random random)
    {
        using var eraser = new SKPaint { BlendMode = SKBlendMode.DstOut, IsAntialias = true };
        for (var i = 0; i < 260; i++)
        {
            eraser.Color = SKColors.Black.WithAlpha((byte)random.Next(60, 200));
            canvas.DrawCircle(random.NextSingle() * Size, random.NextSingle() * Size, 0.3f + random.NextSingle() * 1.1f, eraser);
        }
    }

    private static SKRect CircleBox(float radius) => new(Center - radius, Center - radius, Center + radius, Center + radius);

    private static SKPoint PointAt(float angle, float radius) =>
        new(Center + MathF.Cos(angle) * radius, Center + MathF.Sin(angle) * radius);

    /// <summary>The same in every run, unlike string.GetHashCode.</summary>
    public static int Seed(string text) => text.Aggregate(17, (hash, letter) => unchecked(hash * 31 + letter)) & int.MaxValue;
}
