using GeoGuide.Mobile.Controls;
using GeoGuide.Mobile.Features.Location;
using GeoGuide.Mobile.Features.Narration;
using GeoGuide.Mobile.Features.Sync;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Startup;

/// <summary>Shown once. After choosing a language the visitor hears a story at once, and only then is asked for the location.</summary>
public partial class StartupPage : ContentPage
{
    private readonly PoiStore _store;
    private readonly NarrationPlayer _player;
    private readonly AutoPlayRule _autoPlay;

    private PoiDto? _place;
    private bool _wasPlayed;

    public StartupPage(PoiStore store, NarrationPlayer player, AutoPlayRule autoPlay)
    {
        InitializeComponent();
        _store = store;
        _player = player;
        _autoPlay = autoPlay;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _player.Changed += OnPlayerChanged;
    }

    protected override void OnDisappearing()
    {
        _player.Changed -= OnPlayerChanged;
        base.OnDisappearing();
    }

    // ----- 1. Language -----

    private async void OnLanguageClicked(object? sender, EventArgs e)
    {
        LanguageButtons.IsEnabled = false;
        AppSettings.Language = (string)((Button)sender!).CommandParameter;

        // Shipped with the app, so the first story needs neither the network nor the server.
        _place = (await _store.LoadSavedAsync()).FirstOrDefault();
        ShowTexts();
        if (_place is null)
        {
            ShowStep(LocationStep);
            return;
        }

        ShowStep(StoryStep);
        await _player.CheckVoicesAsync([_place]);
        ShowPlayer();
        await PlayAsync();
    }

    private void ShowTexts()
    {
        FirstStoryLabel.Text = AppText.FirstStory;
        Cover.Place = _place;
        PlaceLabel.Text = _place?.Name;
        StoryLabel.Text = _place is null ? null : Shared.Narration.For(_place, AppSettings.Language!).Text;
        ContinueButton.Text = AppText.Continue;
        WalkTitle.Text = AppText.WalkTitle;
        WalkText.Text = AppText.WalkText;
        PrivacyLabel.Text = AppText.LocationPrivacy;
        LaterButton.Text = AppText.ListenAtHome;
    }

    private void ShowStep(View step)
    {
        foreach (var view in new[] { WelcomeStep, StoryStep, LocationStep })
        {
            view.IsVisible = view == step;
        }

        _ = Motion.RiseAsync(step);
    }

    // ----- 2. First story -----

    private async Task PlayAsync()
    {
        if (_place is null || !_player.CanPlay(_place))
        {
            return;
        }

        // Someone who is already standing there must not hear it a second time on the map.
        _wasPlayed = true;
        _autoPlay.MarkPlayed(_place.Id, DateTimeOffset.UtcNow);
        await _player.PlayAsync(_place, TriggerTypes.Manual);
    }

    private async void OnListenClicked(object? sender, EventArgs e)
    {
        if (_player.Current is not null)
        {
            _player.Stop();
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
        Wave.IsActive = isPlaying;
        Wave.IsVisible = canPlay;
        StatusLabel.Text = !canPlay ? AppText.ReadInstead : isPlaying ? AppText.Playing : _player.Error;
        ListenButton.IsVisible = canPlay;
        ListenButton.Text = isPlaying ? AppText.Stop : _wasPlayed ? AppText.ListenAgain : AppText.Listen;
    }

    private async void OnContinueClicked(object? sender, EventArgs e)
    {
        ContinueButton.IsEnabled = false;
        var isAllowed = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>() == PermissionStatus.Granted;
        AllowButton.Text = isAllowed ? AppText.StartWalking : AppText.AllowLocation;
        LaterButton.IsVisible = !isAllowed;
        ShowStep(LocationStep);
    }

    // ----- 3. Location -----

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
