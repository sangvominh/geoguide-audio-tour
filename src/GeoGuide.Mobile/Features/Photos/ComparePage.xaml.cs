namespace GeoGuide.Mobile.Features.Photos;

/// <summary>The old and the recent photo of a place, as large as the screen allows, with who made them.</summary>
public partial class ComparePage : ContentPage
{
    /// <summary>The rest of the screen is for the name and the credits.</summary>
    private const double LargestShareOfHeight = 0.62;

    private readonly double _widthPerHeight;
    private bool _wasShown;

    public ComparePage(string placeName, PlacePhotos photos)
    {
        InitializeComponent();
        _widthPerHeight = photos.Then!.WidthPerHeight;
        NameLabel.Text = placeName;
        HintLabel.Text = AppText.DragToCompare;
        TextLabel.Text = photos.Text;
        SemanticProperties.SetDescription(BackButton, AppText.Back);
        SemanticProperties.SetDescription(Photos, $"{photos.Then.Credit}. {photos.Now!.Credit}. {photos.Text}");
        Photos.Show(photos.Then, photos.Now);

        AddCredit(photos.Then);
        AddCredit(photos.Now);
        Credits.Add(Caption(AppText.PhotosWereCropped));
        SizeChanged += (_, _) => FitPhotos();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_wasShown)
        {
            _wasShown = true;
            await Task.Delay(600);
            Photos.Hint();
        }
    }

    private void FitPhotos()
    {
        if (Width <= 0 || Height <= 0)
        {
            return;
        }

        var height = Math.Min(Width / _widthPerHeight, Height * LargestShareOfHeight);
        Photos.HeightRequest = height;
        Photos.WidthRequest = height * _widthPerHeight;
    }

    private void AddCredit(PlacePhoto photo)
    {
        Credits.Add(Caption(photo.Credit));
        Credits.Add(new HorizontalStackLayout
        {
            Spacing = 8,
            Children = { Link(AppText.PhotoSource, photo.SourceUrl), Link(AppText.PhotoLicense, photo.LicenseUrl) }
        });
    }

    private static Label Caption(string text)
    {
        var label = new Label { Text = text };
        label.SetDynamicResource(StyleProperty, "CaptionText");
        label.SetDynamicResource(Label.TextColorProperty, "OnBrandMuted");
        return label;
    }

    private static Button Link(string text, string url)
    {
        var button = new Button { Text = text };
        button.SetDynamicResource(StyleProperty, "OnBrandButton");
        button.Clicked += async (_, _) => await Launcher.TryOpenAsync(url);
        return button;
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        BackButton.IsEnabled = false;
        await Navigation.PopModalAsync();
    }
}
