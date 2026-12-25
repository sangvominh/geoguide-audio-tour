using GeoGuide.Mobile.Features.Location;
using GeoGuide.Mobile.Features.Narration;
using GeoGuide.Mobile.Features.Sync;
using GeoGuide.Mobile.Features.Tours;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Map;

/// <summary>
/// The main screen: the map, the list of places and the player.
/// Every new position goes through <see cref="OnPosition"/>, which decides whether to start a narration.
/// </summary>
public partial class MapPage : ContentPage
{
    private static readonly TimeSpan DownloadInterval = TimeSpan.FromMinutes(5);

    /// <summary>A voice keeps downloading after the visitor has come back to the app.</summary>
    private static readonly TimeSpan VoiceCheckInterval = TimeSpan.FromSeconds(10);

    private readonly PoiStore _store;
    private readonly PlaybackLogQueue _logs;
    private readonly LocationTracker _tracker;
    private readonly AutoPlayRule _autoPlay;
    private readonly NarrationPlayer _player;
    private readonly PhoneVoice _voice;
    private readonly TourGuide _tours;
    private readonly PoiMap _map;

    private IReadOnlyList<PoiDto> _pois = [];
    private IReadOnlyList<PoiListItem> _items = [];
    private Position? _position;
    private Guid? _shownTourId;
    private bool _isStarted;

    public MapPage(PoiStore store, PlaybackLogQueue logs, LocationTracker tracker, AutoPlayRule autoPlay, NarrationPlayer player, PhoneVoice voice, TourGuide tours)
    {
        InitializeComponent();
        _store = store;
        _logs = logs;
        _tracker = tracker;
        _autoPlay = autoPlay;
        _player = player;
        _voice = voice;
        _tours = tours;
        _map = new PoiMap(MapView);

        AutoPlaySwitch.IsToggled = AppSettings.AutoPlay;
        ApplyLanguage();

        _map.PlaceTapped += async (_, poi) => await ShowPlaceAsync(poi);
        _tracker.Updated += (_, position) => OnPosition(position);
        _player.Changed += (_, _) => ShowPlayer();
        _player.Changed += (_, _) => MarkStopVisited();
        _tours.Changed += (_, _) => OnTourChanged();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_isStarted)
        {
            return;
        }

        _isStarted = true;
        Window.Resumed += async (_, _) => await StartTrackingAsync();
        Window.Stopped += (_, _) => _tracker.Stop();
        KeepScreenOn();

        await _tours.LoadSavedAsync();
        ShowPlaces(await _store.LoadSavedAsync());
        if (_items.Count > 0)
        {
            _map.CenterOn(_items[0].Poi.Latitude, _items[0].Poi.Longitude);
        }

        await CheckVoicesAsync();
        Dispatcher.StartTimer(VoiceCheckInterval, () =>
        {
            _ = CheckVoicesAsync();
            return true;
        });

        await StartTrackingAsync();
        await DownloadAsync();
        Dispatcher.StartTimer(DownloadInterval, () =>
        {
            _ = DownloadAsync();
            return true;
        });
    }

    // ----- Places -----

    private async Task DownloadAsync()
    {
        var pois = await _store.DownloadAsync();
        if (pois is not null)
        {
            await _tours.DownloadAsync();
            ShowPlaces(pois);
            await _logs.SendPendingAsync();
        }

        ShowPlayer(pois is null ? AppText.Offline : null);
    }

    private void ShowPlaces(IReadOnlyList<PoiDto> pois)
    {
        _pois = pois;
        _tours.UsePlaces(pois);

        // On a tour, only its stops are shown and read aloud.
        var walk = _tours.Walk;
        _shownTourId = walk?.Tour.Id;
        _items = walk is null
            ? pois.Select(poi => new PoiListItem(poi)).ToList()
            : walk.Stops.Select((stop, i) => new PoiListItem(stop, i + 1)).ToList();

        RefreshPlaces();
        _map.ShowPlaces(_items.Select(item => item.Poi), _player.Current?.Id);
        _map.ShowRoute(walk?.Stops ?? []);
    }

    private void RefreshPlaces()
    {
        foreach (var item in _items)
        {
            item.DistanceMeters = _position is null
                ? null
                : GeoDistance.Meters(_position.Latitude, _position.Longitude, item.Poi.Latitude, item.Poi.Longitude);
            item.IsPlaying = item.Poi.Id == _player.Current?.Id;
            item.IsVisited = item.StopNumber is not null && _tours.Walk?.Done.Contains(item.Poi.Id) == true;
        }

        var search = SearchEntry.Text?.Trim() ?? string.Empty;
        var visible = _items
            .Where(item => item.Name.Contains(search, StringComparison.CurrentCultureIgnoreCase)
                || item.Poi.CategoryLabel.Contains(search, StringComparison.CurrentCultureIgnoreCase))
            .OrderBy(item => item.StopNumber ?? 0)
            .ThenBy(item => item.DistanceMeters ?? 0)
            .ThenBy(item => item.Poi.Priority)
            .ToList();

        // Replacing the list resets its scroll position, so only do it when the order changes.
        if (PlaceList.ItemsSource is not List<PoiListItem> shown || !shown.SequenceEqual(visible))
        {
            PlaceList.ItemsSource = visible;
        }

        TourBar.Show(_tours, _position);
    }

    private async Task ShowPlaceAsync(PoiDto poi)
    {
        var narration = Shared.Narration.For(poi, AppSettings.Language ?? Languages.Vietnamese);
        if (await DisplayAlertAsync(poi.Name, narration.Text, AppText.Listen, AppText.Close))
        {
            await PlayAsync(poi);
        }
    }

    // ----- Tour -----

    private void OnTourChanged()
    {
        if (_tours.Walk?.Tour.Id == _shownTourId)
        {
            RefreshPlaces();
            return;
        }

        // A stop that was being read starts again as part of the tour.
        _player.Stop();
        AutoPlaySwitch.IsToggled = AppSettings.AutoPlay;
        ShowPlaces(_pois);
        if (_tours.Walk is not null)
        {
            _map.ZoomTo(_tours.Walk.Stops);
        }
    }

    private void MarkStopVisited()
    {
        if (_player.Current is { } poi)
        {
            _tours.MarkDone(poi.Id);
        }
    }

    // ----- Position and automatic narration -----

    private async Task StartTrackingAsync()
    {
        await _tracker.StartAsync();
        ShowLocation();
    }

    private void OnPosition(Position position)
    {
        var isFirst = _position is null;
        _position = position;
        _map.ShowVisitor(position.Latitude, position.Longitude);
        if (isFirst)
        {
            _map.CenterOn(position.Latitude, position.Longitude);
        }

        RefreshPlaces();
        ShowLocation();

        // A narration in progress is never interrupted by another place; the visitor hears that one afterwards.
        var next = _autoPlay.Update(
            _items.Select(item => item.Poi),
            position.Latitude,
            position.Longitude,
            position.AccuracyMeters,
            DateTimeOffset.UtcNow,
            canPlay: poi => AppSettings.AutoPlay && _player.Current is null && _player.CanPlay(poi));

        if (next is not null)
        {
            _ = _player.PlayAsync(next, TriggerTypes.Gps);
        }
    }

    private void ShowLocation()
    {
        var nearest = _items.MinBy(item => item.DistanceMeters ?? double.MaxValue);

        LocationLabel.Text = _tracker.State switch
        {
            TrackingState.NeedsPermission => AppText.NeedPermission,
            TrackingState.NeedsGps => AppText.TurnOnGps,
            _ when _position is null => AppText.FindingLocation,
            _ when _position.AccuracyMeters > AutoPlayRule.WorstUsableAccuracyMeters => AppText.WeakGps,
            _ when nearest?.DistanceMeters is { } meters => AppText.Nearest(nearest.Name, PoiListItem.FormatDistance(meters)),
            _ => string.Empty
        };
    }

    private async void OnLocationTapped(object? sender, TappedEventArgs e)
    {
        if (_tracker.State == TrackingState.NeedsPermission && !await LocationTracker.RequestPermissionAsync())
        {
            // Android no longer shows the question after two refusals; only its settings can change that.
            AppInfo.ShowSettingsUI();
            return;
        }

        await StartTrackingAsync();
    }

    private void OnRecenterClicked(object? sender, EventArgs e)
    {
        if (_position is not null)
        {
            _map.CenterOn(_position.Latitude, _position.Longitude);
        }
    }

    private void OnAutoPlayToggled(object? sender, ToggledEventArgs e)
    {
        AppSettings.AutoPlay = e.Value;
        KeepScreenOn();
    }

    /// <summary>Android only reports the position while the app is on screen, so the screen must not turn off.</summary>
    private static void KeepScreenOn() => DeviceDisplay.Current.KeepScreenOn = AppSettings.AutoPlay;

    // ----- Voice -----

    private Task CheckVoicesAsync() => _player.CheckVoicesAsync(_items.Select(item => item.Poi));

    private async void OnVoiceClicked(object? sender, EventArgs e)
    {
        if (_player.MissingVoice is { } language
            && await DisplayAlertAsync(AppText.NoVoice(language), AppText.HowToDownloadVoice(language), AppText.Download, AppText.Close))
        {
            await _voice.OpenDownloadAsync(language);
        }
    }

    // ----- Player -----

    private async Task PlayAsync(PoiDto poi)
    {
        _autoPlay.MarkPlayed(poi.Id, DateTimeOffset.UtcNow);
        await _player.PlayAsync(poi, TriggerTypes.Manual);
    }

    private void ShowPlayer(string? idleMessage = null)
    {
        var current = _player.Current;
        PlayerTitle.IsVisible = StopButton.IsVisible = current is not null;
        PlayerTitle.Text = current?.Name;
        PlayerStatus.Text = current is not null ? AppText.Playing : _player.Error ?? idleMessage ?? AppText.Ready;

        VoiceButton.IsVisible = _player.MissingVoice is not null;
        VoiceButton.Text = _player.MissingVoice is { } language ? AppText.TapToDownloadVoice(language) : null;

        RefreshPlaces();
        _map.ShowPlaces(_items.Select(item => item.Poi), current?.Id);
    }

    private async void OnPlayClicked(object? sender, EventArgs e)
    {
        var item = (PoiListItem)((Button)sender!).BindingContext;
        if (item.IsPlaying)
        {
            _player.Stop();
        }
        else
        {
            await PlayAsync(item.Poi);
        }
    }

    private void OnStopClicked(object? sender, EventArgs e) => _player.Stop();

    private async void OnPlaceTapped(object? sender, TappedEventArgs e)
    {
        var poi = ((PoiListItem)((Grid)sender!).BindingContext).Poi;
        _map.CenterOn(poi.Latitude, poi.Longitude);
        await ShowPlaceAsync(poi);
    }

    private void OnSearchChanged(object? sender, TextChangedEventArgs e) => RefreshPlaces();

    // ----- Language -----

    private async void OnLanguageClicked(object? sender, EventArgs e)
    {
        var choice = await DisplayActionSheetAsync(AppText.ChooseLanguage, AppText.Cancel, null, "Tiếng Việt", "English");
        if (choice is "Tiếng Việt" or "English")
        {
            AppSettings.Language = choice == "English" ? Languages.English : Languages.Vietnamese;
            ApplyLanguage();
            await CheckVoicesAsync();
        }
    }

    private void ApplyLanguage()
    {
        LanguageButton.Text = AppSettings.Language == Languages.English ? "EN" : "VI";
        AutoPlayLabel.Text = AppText.AutoPlay;
        SearchEntry.Placeholder = AppText.Search;
        EmptyLabel.Text = AppText.NoPlaces;
        ShowLocation();
        ShowPlayer(_isStarted ? null : AppText.Loading);
    }
}
