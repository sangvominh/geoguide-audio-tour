using GeoGuide.Mobile.Controls;
using GeoGuide.Mobile.Features.Location;
using GeoGuide.Mobile.Features.Map;
using GeoGuide.Mobile.Features.Narration;
using GeoGuide.Mobile.Features.Photos;
using GeoGuide.Mobile.Features.Stamps;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Places;

/// <summary>One place and its stories. Any story can be read and listened to, near the place or from afar.</summary>
public partial class StoryPage : ContentPage
{
    private readonly PoiListItem _item;
    private readonly NarrationPlayer _player;
    private readonly LocationTracker _tracker;
    private readonly StampBook _stamps;
    private readonly IReadOnlyList<Story> _stories;
    private readonly List<StoryRow> _rows;

    private IReadOnlyList<Span> _sentences = [];

    /// <summary>The story on screen; it is also the one the listen button starts.</summary>
    private int _open;

    /// <summary>An error from before belongs to another place.</summary>
    private bool _wasPlayedHere;

    public StoryPage(PoiDto poi, double? distanceMeters, NarrationPlayer player, LocationTracker tracker, StampBook stamps)
    {
        InitializeComponent();
        _item = new PoiListItem(poi) { DistanceMeters = distanceMeters };
        _player = player;
        _tracker = tracker;
        _stamps = stamps;
        _stories = Story.Of(poi, AppSettings.Language ?? Languages.Vietnamese);

        _rows = _stories.Select((story, i) => new StoryRow(i + 1, TitleOf(story), story.Minutes)).ToList();
        for (var i = 0; i < _rows.Count; i++)
        {
            var index = i;
            _rows[i].Clicked += async (_, _) => await OpenAsync(index);
            StoryList.Add(_rows[i]);
        }

        NameLabel.Text = TopNameLabel.Text = poi.Name;
        AutomationProperties.SetIsInAccessibleTree(TopNameLabel, false);
        Cover.Place = poi;
        if (PlacePhotos.For(poi.Id)?.Now is { } photo)
        {
            Photo.Source = photo.Source;
            Photo.Credit = photo.Credit;
            Photo.IsVisible = true;
        }

        OldAndNew.Poi = poi;
        Steps.IsVisible = StoryList.IsVisible = PreviousButton.IsVisible = NextButton.IsVisible = _stories.Count > 1;
        SemanticProperties.SetDescription(BackButton, AppText.Back);
        SemanticProperties.SetDescription(PreviousButton, AppText.PreviousStory);
        SemanticProperties.SetDescription(NextButton, AppText.NextStory);

        _open = IsPlaying ? _player.StoryIndex : NextIndex ?? 0;
        ShowStory();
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

    private bool IsOpenPlaying => IsPlaying && _player.StoryIndex == _open;

    private static string TitleOf(Story story) => story.Title.Length > 0 ? story.Title : AppText.Introduction;

    private void OnPosition(object? sender, Position position)
    {
        _item.DistanceMeters = GeoDistance.Meters(position.Latitude, position.Longitude, _item.Poi.Latitude, _item.Poi.Longitude);
        ShowDetails();
    }

    private void OnScrolled(object? sender, ScrolledEventArgs e) => TopBar.Opacity = Math.Clamp((e.ScrollY - 140) / 60, 0, 1);

    private void ShowDetails() => DetailsLabel.Text = _item.Details;

    // ----- The open story -----

    private void ShowStory()
    {
        var story = _stories[_open];
        NumberLabel.Text = _stories.Count > 1
            ? $"{AppText.StoryNumber(_open + 1, _stories.Count)} • {AppText.StoryLength(story.Minutes)}"
            : AppText.StoryLength(story.Minutes);
        TitleLabel.Text = TitleOf(story);

        _sentences = Sentences.Split(story.Script).Select(sentence => new Span { Text = sentence }).ToList();
        var text = new FormattedString();
        foreach (var sentence in _sentences)
        {
            text.Spans.Add(sentence);
        }

        ScriptLabel.FormattedText = text;

        IReadOnlyList<SourceDto> sources = [.. story.Sources, .. _item.Poi.Sources.Where(source => source.Use == SourceUses.Location)];
        SourcesList.Show(sources);
        SourcesPanel.IsVisible = sources.Count > 0;
        ShowSentence();
    }

    /// <summary>The sentence being read stands out; the whole text is bright while nothing is read.</summary>
    private void ShowSentence()
    {
        var current = IsOpenPlaying ? _player.Sentence : null;
        for (var i = 0; i < _sentences.Count; i++)
        {
            _sentences[i].TextColor = (Color)Application.Current!.Resources[current is null || current == i ? "OnBrand" : "OnBrandMuted"];
        }
    }

    private void OnSentenceChanged(object? sender, EventArgs e) => ShowSentence();

    /// <summary>Opens another story. While this place is being told, the voice goes there too.</summary>
    private async Task OpenAsync(int index)
    {
        if (index == _open || index < 0 || index >= _stories.Count)
        {
            return;
        }

        if (IsPlaying)
        {
            await PlayAsync(index);
        }
        else
        {
            await GoToAsync(index);
            ShowPlayer();
        }
    }

    private async Task GoToAsync(int index)
    {
        _open = index;
        _ = Scroll.ScrollToAsync(0, 0, true);
        await Motion.SwapAsync(StoryPanel, ShowStory);
    }

    // ----- Player -----

    private async Task PlayAsync(int index)
    {
        _wasPlayedHere = true;
        await _player.PlayAsync(_item.Poi, TriggerTypes.Manual, index);
    }

    /// <summary>The story to go on with, if it belongs to this place.</summary>
    private int? NextIndex => _player.Next is { } next && next.Poi.Id == _item.Poi.Id ? next.StoryIndex : null;

    private void OnPlayerChanged(object? sender, EventArgs e)
    {
        // After a story that started by itself, the page is ready for the next one.
        if (!IsPlaying && NextIndex is { } next && next != _open)
        {
            _ = GoToAsync(next);
        }

        ShowPlayer();
    }

    private async void ShowPlayer()
    {
        // When one story ends and the next one starts, the page follows.
        if (IsPlaying && _open != _player.StoryIndex)
        {
            _ = GoToAsync(_player.StoryIndex);
        }

        ListenButton.Text = IsPlaying ? AppText.Stop : _open == NextIndex ? AppText.ListenOn : AppText.Listen;
        PreviousButton.IsEnabled = _open > 0;
        NextButton.IsEnabled = _open < _stories.Count - 1;
        Wave.IsVisible = Wave.IsActive = IsPlaying;
        StatusLabel.Text = IsPlaying ? AppText.Playing : _wasPlayedHere ? _player.Error : null;
        StatusPanel.IsVisible = !string.IsNullOrEmpty(StatusLabel.Text);
        ShowSentence();

        var heardIds = await _stamps.GetHeardStoriesAsync();
        var heard = _stories.Select(story => heardIds.Contains(story.Id)).ToList();
        Steps.Show(heard, _open);
        for (var i = 0; i < _rows.Count; i++)
        {
            _rows[i].Show(isOpen: i == _open, isHeard: heard[i]);
        }
    }

    private async void OnListenClicked(object? sender, EventArgs e)
    {
        if (IsPlaying)
        {
            _player.Stop();
        }
        else
        {
            await PlayAsync(_open);
        }
    }

    private async void OnPreviousClicked(object? sender, EventArgs e) => await OpenAsync(_open - 1);

    private async void OnNextClicked(object? sender, EventArgs e) => await OpenAsync(_open + 1);

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        BackButton.IsEnabled = false;
        await Navigation.PopModalAsync();
    }
}
