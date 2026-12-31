using GeoGuide.Mobile.Controls;
using GeoGuide.Mobile.Features.Location;
using GeoGuide.Mobile.Features.Narration;
using GeoGuide.Mobile.Features.Photos;
using GeoGuide.Mobile.Features.Sync;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Startup;

/// <summary>Shown once. After choosing a language the visitor hears a story at once, and only then is asked for the location.</summary>
public partial class StartupPage : ContentPage
{
    /// <summary>The central post office: its old and its recent photo are taken from the same spot.</summary>
    private static readonly Guid WelcomePlace = Guid.Parse("97076944-e23c-593b-9465-879238695de6");

    private static readonly TimeSpan PhotoDuration = TimeSpan.FromSeconds(2.5);
    private const uint PhotoFade = 1500;

    /// <summary>A voice keeps downloading after the visitor has come back to the app.</summary>
    private static readonly TimeSpan VoiceCheckInterval = TimeSpan.FromSeconds(5);

    /// <summary>Android may build the screen again at any time; the visitor does not have to go back a step then.</summary>
    private static bool _hasContinued;

    private readonly PoiStore _store;
    private readonly NarrationPlayer _player;
    private readonly PhoneVoice _voice;

    private PoiDto? _place;
    private IReadOnlyList<Story> _stories = [];
    private int _shownStory;
    private bool _wasPlayed;

    public StartupPage(PoiStore store, NarrationPlayer player, PhoneVoice voice)
    {
        InitializeComponent();
        _store = store;
        _player = player;
        _voice = voice;

        var photos = PlacePhotos.For(WelcomePlace);
        ShowPhoto(WelcomeNow, photos?.Now);
        ShowPhoto(WelcomeThen, photos?.Then);
        WelcomeStep.IsVisible = !AppSettings.IsStartingUp;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _player.Changed += OnPlayerChanged;
        _player.SentenceChanged += OnSentenceChanged;
        if (AppSettings.IsStartingUp && _place is null)
        {
            _ = ShowFirstStoryAsync();
        }
        else
        {
            _ = ShowThenAndNowAsync();
        }
    }

    protected override void OnDisappearing()
    {
        _player.Changed -= OnPlayerChanged;
        _player.SentenceChanged -= OnSentenceChanged;
        base.OnDisappearing();
    }

    // ----- 1. Language -----

    /// <summary>The same building fades between a hundred years ago and today until a language is chosen.</summary>
    private async Task ShowThenAndNowAsync()
    {
        if (Motion.IsReduced || WelcomeThen.Source is null)
        {
            return;
        }

        WelcomeThen.Opacity = 1;
        while (WelcomeStep.IsVisible && Window is not null)
        {
            await Task.Delay(PhotoDuration);
            await WelcomeThen.FadeToAsync(WelcomeThen.Opacity > 0.5 ? 0 : 1, PhotoFade, Easing.SinInOut);
        }
    }

    private static void ShowPhoto(PhotoView view, PlacePhoto? photo)
    {
        view.Source = photo?.Source;
        view.Credit = photo?.Credit;
        view.IsVisible = photo is not null;
    }

    private async void OnLanguageClicked(object? sender, EventArgs e)
    {
        LanguageButtons.IsEnabled = false;
        AppSettings.Language = (string)((Button)sender!).CommandParameter;
        AppSettings.IsStartingUp = true;
        await ShowFirstStoryAsync();
    }

    // ----- 2. First story -----

    private async Task ShowFirstStoryAsync()
    {
        // Shipped with the app, so the first story needs neither the network nor the server.
        var places = await _store.LoadSavedAsync();
        _place = places.FirstOrDefault(place => place.Stories.Count > 0) ?? places.FirstOrDefault();
        ShowTexts();
        if (_place is null || _hasContinued)
        {
            await ShowLocationStepAsync();
            return;
        }

        ShowStep(StoryStep);
        await _player.CheckVoicesAsync([_place]);
        ShowPlayer();
        if (_player.Current is null)
        {
            await PlayAsync();
        }

        if (!_player.CanPlay(_place))
        {
            Dispatcher.StartTimer(VoiceCheckInterval, () =>
            {
                _ = PlayWithNewVoiceAsync();
                return IsWaitingForVoice;
            });
        }
    }

    /// <summary>
    /// False as soon as the visitor has gone on, also in a screen that Android has replaced:
    /// it would otherwise talk over the map when the voice arrives.
    /// </summary>
    private bool IsWaitingForVoice => !_wasPlayed && !_hasContinued && StoryStep.IsVisible && Window is not null;

    /// <summary>Starts the story when the voice has arrived.</summary>
    private async Task PlayWithNewVoiceAsync()
    {
        await _player.CheckVoicesAsync([_place!]);
        if (IsWaitingForVoice && _player.Current is null)
        {
            await PlayAsync();
        }
    }

    private void ShowTexts()
    {
        FirstStoryLabel.Text = AppText.FirstStory;
        ContinueButton.Text = AppText.Continue;
        WalkTitle.Text = AppText.WalkTitle;
        WalkText.Text = AppText.WalkText;
        PrivacyLabel.Text = AppText.LocationPrivacy;
        LaterButton.Text = AppText.ListenAtHome;
        if (_place is not null)
        {
            _stories = Story.Of(_place, AppSettings.Language!);
            PlaceLabel.Text = _place.Name;
            Cover.Place = _place;
            ShowPhoto(StoryPhoto, PlacePhotos.For(_place.Id)?.Now);
            ShowStory(0);
        }
    }

    private void ShowStep(View step)
    {
        foreach (var view in new[] { WelcomeStep, StoryStep, LocationStep })
        {
            view.IsVisible = view == step;
        }

        _ = Motion.RiseAsync(step);
    }

    private async Task PlayAsync()
    {
        if (_place is null || !_player.CanPlay(_place))
        {
            return;
        }

        _wasPlayed = true;
        await _player.PlayAsync(_place, TriggerTypes.Manual, _shownStory);
    }

    private void ShowStory(int index)
    {
        _shownStory = index;
        StoryTitle.Text = _stories[index].Title.Length > 0 ? _stories[index].Title : _place!.Name;
        StoryLabel.Show(_stories[index].Script);
    }

    private void OnSentenceChanged(object? sender, EventArgs e) => StoryLabel.Highlight(_player.Sentence);

    private async void OnListenClicked(object? sender, EventArgs e)
    {
        if (_player.Current is not null)
        {
            _player.Stop();
        }
        else if (!_player.CanPlay(_place!) && _player.MissingVoice is { } language)
        {
            if (await DisplayAlertAsync(AppText.NoVoice(language), AppText.HowToDownloadVoice(language), AppText.Download, AppText.Close))
            {
                await _voice.OpenDownloadAsync(language);
            }
        }
        else
        {
            await PlayAsync();
        }
    }

    private void OnPlayerChanged(object? sender, EventArgs e) => ShowPlayer();

    private void ShowPlayer()
    {
        var isPlaying = _player.Current is not null;
        var canPlay = _place is not null && _player.CanPlay(_place);
        if (isPlaying && _player.StoryIndex != _shownStory)
        {
            // The voice went on with the next story of this place.
            ShowStory(_player.StoryIndex);
        }
        else if (!isPlaying)
        {
            StoryLabel.Highlight(null);
        }

        Wave.IsActive = isPlaying;
        Wave.IsVisible = canPlay;
        StatusLabel.Text = !canPlay ? AppText.ReadInstead : isPlaying ? AppText.Playing : _player.Error;
        ListenButton.Text = !canPlay ? AppText.Download : isPlaying ? AppText.Stop : _wasPlayed ? AppText.ListenAgain : AppText.Listen;
    }

    private async void OnContinueClicked(object? sender, EventArgs e)
    {
        ContinueButton.IsEnabled = false;
        _hasContinued = true;
        await ShowLocationStepAsync();
    }

    // ----- 3. Location -----

    private async Task ShowLocationStepAsync()
    {
        var isAllowed = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>() == PermissionStatus.Granted;
        AllowButton.Text = isAllowed ? AppText.StartWalking : AppText.AllowLocation;
        LaterButton.IsVisible = !isAllowed;
        ShowStep(LocationStep);
    }

    private async void OnAllowClicked(object? sender, EventArgs e)
    {
        AllowButton.IsEnabled = false;

        // The map also works without permission, and asks again there.
        await LocationTracker.RequestPermissionAsync();
        ShowMap();
    }

    private void OnLaterClicked(object? sender, EventArgs e)
    {
        LaterButton.IsEnabled = false;
        ShowMap();
    }

    /// <summary>A story that is still being read goes on there.</summary>
    private static void ShowMap() => ((App)Application.Current!).ShowMap();
}
