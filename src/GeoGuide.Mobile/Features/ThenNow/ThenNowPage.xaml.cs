using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.ThenNow;

/// <summary>Old and recent photos of one place after another, with their sources.</summary>
public partial class ThenNowPage : ContentPage
{
    /// <summary>All photos are cut to this shape.</summary>
    private const double PhotoHeightPerWidth = 3.0 / 4;

    private readonly IReadOnlyList<ThenNowPair> _pairs;
    private int _index;

    public ThenNowPage(IReadOnlyList<ThenNowPair> pairs, int first = 0)
    {
        InitializeComponent();
        _pairs = pairs;
        _index = first;

        TitleLabel.Text = AppText.ThenNow;
        PreviousButton.Text = AppText.Previous;
        NextButton.Text = AppText.Next;
        Steps.IsVisible = pairs.Count > 1;
        SemanticProperties.SetDescription(BackButton, AppText.Back);

        // In landscape the photos leave room for the text.
        SizeChanged += (_, _) => Photos.HeightRequest = Math.Min(Width * PhotoHeightPerWidth, Height * 0.6);
        ShowPair();
    }

    private void ShowPair()
    {
        var pair = _pairs[_index];
        NameLabel.Text = AppText.Name(pair);
        TextLabel.Text = AppText.Text(pair);
        CountLabel.Text = $"{_index + 1}/{_pairs.Count}";
        Photos.Show(pair);

        Credits.Clear();
        Credits.Add(Credit(pair.Then));
        Credits.Add(Credit(pair.Now));
        Credits.Add(new Label { Text = AppText.Cropped, Style = (Style)Application.Current!.Resources["CaptionText"] });
    }

    private static Label Credit(ThenNowPhoto photo)
    {
        var label = new Label
        {
            Text = AppText.Credit(photo),
            Style = (Style)Application.Current!.Resources["CaptionText"],
            TextColor = (Color)Application.Current.Resources["Primary"],
            TextDecorations = TextDecorations.Underline,
            Padding = new Thickness(0, 8)
        };
        SemanticProperties.SetHint(label, AppText.OpenSource);

        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) => await Launcher.TryOpenAsync(photo.SourceUrl);
        label.GestureRecognizers.Add(tap);
        return label;
    }

    private void OnPreviousClicked(object? sender, EventArgs e) => Step(-1);

    private void OnNextClicked(object? sender, EventArgs e) => Step(1);

    private void Step(int by)
    {
        _index = (_index + by + _pairs.Count) % _pairs.Count;
        ShowPair();
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        BackButton.IsEnabled = false;
        await Navigation.PopModalAsync();
    }
}
