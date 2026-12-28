using GeoGuide.Mobile.Features.Location;
using GeoGuide.Mobile.Features.Map;
using GeoGuide.Mobile.Features.Narration;
using GeoGuide.Mobile.Features.Stamps;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Places;

/// <summary>One place and its stories. Any story can be opened, read and listened to, near the place or from afar.</summary>
public partial class PlacePage : ContentPage
{
    private readonly PoiListItem _item;
    private readonly NarrationPlayer _player;
    private readonly LocationTracker _tracker;
    private readonly StampBook _stamps;
    private readonly Func<PoiDto, int, Task> _play;
    private readonly List<Story> _stories;
    private readonly List<StoryCard> _cards;

    /// <summary>The story whose text is shown; it is also the one the listen button starts.</summary>
    private int _open;

    /// <summary>An error from before belongs to another place.</summary>
    private bool _wasPlayedHere;

    /// <param name="play">Tells the stories of a place from the one that the visitor chose.</param>
    public PlacePage(PoiDto poi, double? distanceMeters, NarrationPlayer player, LocationTracker tracker, StampBook stamps, Func<PoiDto, int, Task> play)
    {
        InitializeComponent();
        _item = new PoiListItem(poi) { DistanceMeters = distanceMeters };
        _player = player;
        _tracker = tracker;
        _stamps = stamps;
        _play = play;

        NameLabel.Text = poi.Name;
        _stories = [.. Story.Of(poi, AppSettings.Language ?? Languages.Vietnamese)];
        _cards = _stories.Select((story, i) => new StoryCard(story, i + 1, _stories.Count)).ToList();
        for (var i = 0; i < _cards.Count; i++)
        {
            var index = i;
            _cards[i].Tapped += async (_, _) => await OpenAsync(index);
            StoryList.Add(_cards[i]);
        }

        // The description is always Vietnamese, and a place without a script already reads it aloud.
        DescriptionLabel.Text = poi.Description;
        DescriptionLabel.IsVisible = AppSettings.Language != Languages.English
            && !string.IsNullOrWhiteSpace(poi.Description)
            && !_stories[0].Script.Contains(poi.Description);

        PreviousButton.IsVisible = NextButton.IsVisible = _stories.Count > 1;
        SemanticProperties.SetDescription(BackButton, AppText.Back);
        SemanticProperties.SetDescription(PreviousButton, AppText.PreviousStory);
        SemanticProperties.SetDescription(NextButton, AppText.NextStory);

        _open = IsPlaying ? _player.StoryIndex : _player.Next is { } next && next.Poi.Id == poi.Id ? next.StoryIndex : 0;
        ShowDetails();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _player.Changed += OnPlayerChanged;
        _player.SentenceChanged += OnSentenceChanged;
        _tracker.Updated += OnPosition;
        ShowPlayer();
    }

    protected override void OnDisappearing()
    {
        _player.Changed -= OnPlayerChanged;
        _player.SentenceChanged -= OnSentenceChanged;
        _tracker.Updated -= OnPosition;
        base.OnDisappearing();
    }

    private bool IsPlaying => _player.Current?.Id == _item.Poi.Id;

    private void OnPlayerChanged(object? sender, EventArgs e) => ShowPlayer();

    private void OnSentenceChanged(object? sender, EventArgs e)
    {
        if (IsPlaying)
        {
            _cards[_player.StoryIndex].Mark(_player.Sentence);
        }
    }

    private void OnPosition(object? sender, Position position)
    {
        _item.DistanceMeters = GeoDistance.Meters(position.Latitude, position.Longitude, _item.Poi.Latitude, _item.Poi.Longitude);
        ShowDetails();
    }

    private void ShowDetails() => DetailsLabel.Text = _item.Details;

    private async void ShowPlayer()
    {
        // When one story ends and the next one starts, the page follows.
        if (IsPlaying && _open != _player.StoryIndex)
        {
            _open = _player.StoryIndex;
            _ = ScrollToOpenAsync();
        }

        ListenButton.Text = IsPlaying ? AppText.Stop : _stories.Count > 1 && _open == 0 ? AppText.ListenToAll : AppText.Listen;
        PreviousButton.IsEnabled = _open > 0;
        NextButton.IsEnabled = _open < _stories.Count - 1;
        StatusLabel.Text = IsPlaying ? AppText.Playing : _wasPlayedHere ? _player.Error : null;
        StatusLabel.IsVisible = !string.IsNullOrEmpty(StatusLabel.Text);

        var heard = await _stamps.GetHeardStoriesAsync();
        for (var i = 0; i < _cards.Count; i++)
        {
            var isPlaying = IsPlaying && _player.StoryIndex == i;
            _cards[i].Show(i == _open, isPlaying, heard.Contains(_stories[i].Id));
            _cards[i].Mark(isPlaying ? _player.Sentence : null);
        }
    }

    /// <summary>Opens another story. While this place is being told, the voice goes there too.</summary>
    private async Task OpenAsync(int index)
    {
        if (index == _open)
        {
            return;
        }

        _open = index;
        if (IsPlaying)
        {
            await PlayOpenAsync();
        }
        else
        {
            ShowPlayer();
            await ScrollToOpenAsync();
        }
    }

    private async Task PlayOpenAsync()
    {
        _wasPlayedHere = true;
        _ = ScrollToOpenAsync();
        await _play(_item.Poi, _open);
    }

    private async Task ScrollToOpenAsync()
    {
        // The cards take their new height first.
        await Task.Delay(100);
        await Scroll.ScrollToAsync(_cards[_open], ScrollToPosition.Start, true);
    }

    private async void OnListenClicked(object? sender, EventArgs e)
    {
        if (IsPlaying)
        {
            _player.Stop();
        }
        else
        {
            await PlayOpenAsync();
        }
    }

    private async void OnPreviousClicked(object? sender, EventArgs e) => await OpenAsync(Math.Max(0, _open - 1));

    private async void OnNextClicked(object? sender, EventArgs e) => await OpenAsync(Math.Min(_stories.Count - 1, _open + 1));

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        BackButton.IsEnabled = false;
        await Navigation.PopModalAsync();
    }
}
