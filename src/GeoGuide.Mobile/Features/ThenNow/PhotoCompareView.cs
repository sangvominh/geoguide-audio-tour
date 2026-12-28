using GeoGuide.Mobile.Controls;
using GeoGuide.Shared;
using Microsoft.Maui.Controls.Shapes;

namespace GeoGuide.Mobile.Features.ThenNow;

/// <summary>Two photos on top of each other: the old one on the left of a line that the visitor drags.</summary>
public sealed class PhotoCompareView : ContentView
{
    private const double HandleSize = 48;

    private readonly Image _then = new() { Aspect = Aspect.AspectFill };
    private readonly Image _now = new() { Aspect = Aspect.AspectFill };
    private readonly Label _thenLabel = Caption(LayoutOptions.Start);
    private readonly Label _nowLabel = Caption(LayoutOptions.End);
    private readonly BoxView _line = new() { Color = Colors.White, WidthRequest = 3, HorizontalOptions = LayoutOptions.Start, InputTransparent = true };
    private readonly Border _handle;

    /// <summary>Where the line is, from 0 (only the recent photo) to 1 (only the old one).</summary>
    private double _split = 0.5;
    private double _splitAtStart;

    public PhotoCompareView()
    {
        _handle = new Border
        {
            WidthRequest = HandleSize,
            HeightRequest = HandleSize,
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Center,
            BackgroundColor = Colors.White,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = HandleSize / 2 },
            InputTransparent = true,
            Content = new Label
            {
                Text = Icons.Compare,
                FontFamily = "MaterialIcons",
                FontSize = 28,
                TextColor = (Color)Application.Current!.Resources["Accent"],
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            }
        };

        var layers = new Grid { IsClippedToBounds = true };
        layers.Add(_now);
        layers.Add(_then);
        layers.Add(_nowLabel);
        layers.Add(_thenLabel);
        layers.Add(_line);
        layers.Add(_handle);

        var pan = new PanGestureRecognizer();
        pan.PanUpdated += OnPan;
        layers.GestureRecognizers.Add(pan);
        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, e) => MoveTo((e.GetPosition(layers)?.X ?? Width / 2) / Width);
        layers.GestureRecognizers.Add(tap);

        Content = layers;
        SizeChanged += (_, _) => MoveTo(_split);
    }

    public void Show(ThenNowPair pair)
    {
        _then.Source = Photo(pair.Then);
        _now.Source = Photo(pair.Now);
        _thenLabel.Text = AppText.Then(pair.Then.Year);
        _nowLabel.Text = AppText.Now(pair.Now.Year);
        SemanticProperties.SetDescription(this, $"{AppText.Name(pair)}. {AppText.ThenNowHint}");
        MoveTo(0.5);
    }

    private static ImageSource Photo(ThenNowPhoto photo) =>
        ImageSource.FromStream(_ => FileSystem.OpenAppPackageFileAsync($"then-now/{photo.File}"));

    private void OnPan(object? sender, PanUpdatedEventArgs e)
    {
        if (e.StatusType == GestureStatus.Started)
        {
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
        if (Width <= 0 || Height <= 0)
        {
            return;
        }

        var x = _split * Width;
        _then.Clip = new RectangleGeometry(new Rect(0, 0, x, Height));
        _line.TranslationX = x - _line.WidthRequest / 2;
        _handle.TranslationX = Math.Clamp(x - HandleSize / 2, 0, Width - HandleSize);

        // A label says which photo is visible, so it goes away together with its photo.
        _thenLabel.Opacity = _split > 0.3 ? 1 : 0;
        _nowLabel.Opacity = _split < 0.7 ? 1 : 0;
    }

    private static Label Caption(LayoutOptions side) => new()
    {
        HorizontalOptions = side,
        VerticalOptions = LayoutOptions.Start,
        Margin = 12,
        Padding = new Thickness(10, 4),
        FontSize = 14,
        FontFamily = "OpenSansSemibold",
        TextColor = Colors.White,
        BackgroundColor = Color.FromArgb("#B30D2340"),
        InputTransparent = true
    };
}
