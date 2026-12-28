using GeoGuide.Mobile.Features.Location;
using GeoGuide.Mobile.Features.Map;
using GeoGuide.Mobile.Features.Narration;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Places;

/// <summary>One place: its introduction to read, and a large button to listen to it.</summary>
public partial class PlacePage : ContentPage
{
    private readonly PoiListItem _item;
    private readonly NarrationPlayer _player;
    private readonly LocationTracker _tracker;
    private readonly Func<PoiDto, Task> _play;

    /// <summary>An error from before belongs to another place.</summary>
    private bool _wasPlayedHere;

    /// <param name="play">Starts the narration of a place that the visitor chose.</param>
    public PlacePage(PoiDto poi, double? distanceMeters, NarrationPlayer player, LocationTracker tracker, Func<PoiDto, Task> play)
    {
        InitializeComponent();
        _item = new PoiListItem(poi) { DistanceMeters = distanceMeters };
        _player = player;
        _tracker = tracker;
        _play = play;

        var narration = Shared.Narration.For(poi, AppSettings.Language ?? Languages.Vietnamese);
        NameLabel.Text = poi.Name;
        Photos.Poi = poi;
        NarrationLabel.Text = narration.Text;
        SourcesList.Show(poi.Sources);

        // The description is always Vietnamese, and a place without a script already reads it aloud.
        DescriptionLabel.Text = poi.Description;
        DescriptionLabel.IsVisible = AppSettings.Language != Languages.English
            && !string.IsNullOrWhiteSpace(poi.Description)
            && !narration.Text.Contains(poi.Description);

        SemanticProperties.SetDescription(BackButton, AppText.Back);
        ShowDetails();
        ShowPlayer();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _player.Changed += OnPlayerChanged;
        _tracker.Updated += OnPosition;
        ShowPlayer();
    }

    protected override void OnDisappearing()
    {
        _player.Changed -= OnPlayerChanged;
        _tracker.Updated -= OnPosition;
        base.OnDisappearing();
    }

    private bool IsPlaying => _player.Current?.Id == _item.Poi.Id;

    private void OnPlayerChanged(object? sender, EventArgs e) => ShowPlayer();

    private void OnPosition(object? sender, Position position)
    {
        _item.DistanceMeters = GeoDistance.Meters(position.Latitude, position.Longitude, _item.Poi.Latitude, _item.Poi.Longitude);
        ShowDetails();
    }

    private void ShowDetails() => DetailsLabel.Text = _item.Details;

    private void ShowPlayer()
    {
        ListenButton.Text = IsPlaying ? AppText.Stop : AppText.Listen;
        StatusLabel.Text = IsPlaying ? AppText.Playing : _wasPlayedHere ? _player.Error : null;
        StatusLabel.IsVisible = !string.IsNullOrEmpty(StatusLabel.Text);
    }

    private async void OnListenClicked(object? sender, EventArgs e)
    {
        if (IsPlaying)
        {
            _player.Stop();
        }
        else
        {
            _wasPlayedHere = true;
            await _play(_item.Poi);
        }
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        BackButton.IsEnabled = false;
        await Navigation.PopModalAsync();
    }
}
