namespace GeoGuide.Mobile.Controls;

/// <summary>
/// A real photo that fills its space, with who made it. Without a photo it is a plain dark area:
/// the app never shows a stand-in picture.
/// </summary>
public partial class PhotoView : ContentView
{
    public static readonly BindableProperty SourceProperty = BindableProperty.Create(
        nameof(Source), typeof(ImageSource), typeof(PhotoView),
        propertyChanged: (view, _, value) => ((PhotoView)view).Photo.Source = (ImageSource?)value);

    public static readonly BindableProperty CreditProperty = BindableProperty.Create(
        nameof(Credit), typeof(string), typeof(PhotoView),
        propertyChanged: (view, _, value) => ((PhotoView)view).ShowCredit((string?)value));

    public static readonly BindableProperty HasShadeProperty = BindableProperty.Create(
        nameof(HasShade), typeof(bool), typeof(PhotoView), true,
        propertyChanged: (view, _, value) => ((PhotoView)view).Shade.IsVisible = (bool)value);

    private const uint DriftDuration = 14000;
    private const double DriftScale = 1.08;

    public PhotoView()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            if (IsDrifting && !Motion.IsReduced)
            {
                _ = Photo.ScaleToAsync(DriftScale, DriftDuration, Easing.SinInOut);
            }
        };
        Unloaded += (_, _) => Photo.CancelAnimations();
    }

    /// <summary>The photo comes a little closer, very slowly. For the one large photo of a screen.</summary>
    public bool IsDrifting { get; set; }

    public ImageSource? Source
    {
        get => (ImageSource?)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>Year, maker and license, for example "1882, Émile Gsell, Gallica".</summary>
    public string? Credit
    {
        get => (string?)GetValue(CreditProperty);
        set => SetValue(CreditProperty, value);
    }

    /// <summary>Set to false when nothing is written over the photo.</summary>
    public bool HasShade
    {
        get => (bool)GetValue(HasShadeProperty);
        set => SetValue(HasShadeProperty, value);
    }

    private void ShowCredit(string? credit)
    {
        CreditLabel.Text = credit;
        CreditLabel.IsVisible = !string.IsNullOrWhiteSpace(credit);
    }
}
