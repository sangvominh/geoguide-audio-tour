using GeoGuide.Mobile.Controls;
using Microsoft.Maui.Controls.Shapes;

namespace GeoGuide.Mobile.Features.Photos;

/// <summary>Two photos on top of each other: the old one on the left of a line that the visitor drags.</summary>
public sealed class PhotoCompareView : ContentView
{
    private const double HandleSize = 48;

    /// <summary>Where a year disappears, because hardly anything of its photo is left.</summary>
    private const double YearNeeds = 0.25;

    private readonly Image _then = new() { Aspect = Aspect.AspectFill };
    private readonly Image _now = new() { Aspect = Aspect.AspectFill };
    private readonly Label _thenYear = Year(LayoutOptions.Start);
    private readonly Label _nowYear = Year(LayoutOptions.End);
    private readonly BoxView _line = new() { WidthRequest = 3, HorizontalOptions = LayoutOptions.Start };
    private readonly Border _handle;

    /// <summary>Where the line is, from 0 (only the recent photo) to 1 (only the old one).</summary>
    private double _split = 0.5;
    private double _splitAtStart;
    private string _thenCredit = string.Empty;
    private string _nowCredit = string.Empty;

    public PhotoCompareView()
    {
        _line.SetDynamicResource(BoxView.ColorProperty, "Accent");
        var arrows = new Label { Text = Icons.Drag, HorizontalOptions = LayoutOptions.Center };
        arrows.SetDynamicResource(StyleProperty, "IconText");
        arrows.SetDynamicResource(Label.TextColorProperty, "OnAccent");
        _handle = new Border
        {
            WidthRequest = HandleSize,
            HeightRequest = HandleSize,
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Center,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = HandleSize / 2 },
            Content = arrows
        };
        _handle.SetDynamicResource(BackgroundColorProperty, "Accent");

        // Only the grid takes touches, so that a drag can start anywhere on the photos.
        var layers = new Grid { IsClippedToBounds = true };
        foreach (var layer in new View[] { _now, _then, _nowYear, _thenYear, _line, _handle })
        {
            layer.InputTransparent = true;
            layers.Add(layer);
        }

        var pan = new PanGestureRecognizer();
        pan.PanUpdated += OnPan;
        layers.GestureRecognizers.Add(pan);

        Content = layers;
        SizeChanged += (_, _) => MoveTo(_split);
    }

    /// <summary>The line can be dragged. Without it the photos stay half and half.</summary>
    public bool CanDrag
    {
        get => _handle.IsVisible;
        set
        {
            _handle.IsVisible = value;
            InputTransparent = !value;
        }
    }

    public void Show(PlacePhoto then, PlacePhoto now)
    {
        _then.Source = then.Source;
        _now.Source = now.Source;
        _thenYear.Text = then.Year;
        _nowYear.Text = now.Year;
        _thenCredit = then.Credit;
        _nowCredit = now.Credit;
        MoveTo(_split);
    }

    /// <summary>Moves the line a little to each side once, so that the visitor sees that it moves.</summary>
    public void Hint()
    {
        if (Motion.IsReduced)
        {
            return;
        }

        new Animation
        {
            { 0, 0.35, new Animation(MoveTo, 0.5, 0.65, Easing.CubicInOut) },
            { 0.35, 0.75, new Animation(MoveTo, 0.65, 0.4, Easing.CubicInOut) },
            { 0.75, 1, new Animation(MoveTo, 0.4, 0.5, Easing.CubicInOut) }
        }.Commit(this, nameof(Hint), length: 4 * Motion.Appear);
    }

    private void OnPan(object? sender, PanUpdatedEventArgs e)
    {
        if (e.StatusType == GestureStatus.Started)
        {
            this.AbortAnimation(nameof(Hint));
            _splitAtStart = _split;
        }
        else if (e.StatusType == GestureStatus.Running && Width > 0)
        {
            MoveTo(_splitAtStart + e.TotalX / Width);
        }
    }

    private void MoveTo(double split)
    {
        _split = Math.Clamp(split, 0, 1);
        var showsThen = _split > YearNeeds;
        var showsNow = _split < 1 - YearNeeds;
        if (CanDrag)
        {
            SemanticProperties.SetDescription(this, AppText.PhotosShown(showsThen ? _thenCredit : null, showsNow ? _nowCredit : null));
        }

        if (Width <= 0 || Height <= 0)
        {
            return;
        }

        var x = _split * Width;
        _then.Clip = new RectangleGeometry(new Rect(0, 0, x, Height));
        _line.TranslationX = x - _line.WidthRequest / 2;
        _handle.TranslationX = Math.Clamp(x - HandleSize / 2, 0, Width - HandleSize);
        _thenYear.Opacity = showsThen ? 1 : 0;
        _nowYear.Opacity = showsNow ? 1 : 0;
    }

    private static Label Year(LayoutOptions side)
    {
        var label = new Label { HorizontalOptions = side, VerticalOptions = LayoutOptions.Start, Padding = new Thickness(12, 4) };
        label.SetDynamicResource(StyleProperty, "StoryTitleText");
        label.SetDynamicResource(Label.TextColorProperty, "OnBrand");
        label.SetDynamicResource(BackgroundColorProperty, "Brand");
        return label;
    }
}
