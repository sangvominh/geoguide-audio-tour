using GeoGuide.Mobile.Features.Location;
using GeoGuide.Mobile.Features.Narration;
using GeoGuide.Mobile.Features.Places;
using GeoGuide.Mobile.Features.Scan;
using GeoGuide.Mobile.Features.Stamps;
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

    /// <summary>Nobody walks this far between two positions, which are about 3 seconds apart.</summary>
    private const double JumpMeters = 500;

    private readonly PoiStore _store;
    private readonly PlaybackLogQueue _logs;
    private readonly LocationTracker _tracker;
    private readonly AutoPlayRule _autoPlay;
    private readonly NarrationPlayer _player;
    private readonly PhoneVoice _voice;
    private readonly TourGuide _tours;
    private readonly PlaceLinkInbox _links;
    private readonly StampBook _stamps;
    private readonly PoiMap _map;

    private IReadOnlyList<PoiDto> _pois = [];
    private IReadOnlyList<PoiListItem> _items = [];
    private Position? _position;
    private Task _download = Task.CompletedTask;
    private bool _downloadFailed;
    private Guid? _shownTourId;
    private bool _isStarted;

    public MapPage(PoiStore store, PlaybackLogQueue logs, LocationTracker tracker, AutoPlayRule autoPlay, NarrationPlayer player, PhoneVoice voice, TourGuide tours, PlaceLinkInbox links, StampBook stamps)
    {
        InitializeComponent();
        _store = store;
        _logs = logs;
        _tracker = tracker;
        _autoPlay = autoPlay;
        _player = player;
        _voice = voice;
        _tours = tours;
        _links = links;
        _stamps = stamps;
        _map = new PoiMap(MapView);

        AutoPlaySwitch.IsToggled = AppSettings.AutoPlay;
        ApplyLanguage();

        _map.PlaceTapped += async (_, poi) => await ShowPlaceAsync(poi);
        _tracker.Updated += (_, position) => OnPosition(position);
        _tracker.StateChanged += (_, _) => OnTrackingChanged();
        _player.Changed += (_, _) => ShowPlayer();
        _player.Changed += (_, _) => MarkStopVisited();
        _tours.Changed += (_, _) => OnTourChanged();
        _stamps.Earned += (_, stamp) => OnStampEarned(stamp);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ShowNewStamp();
        if (_isStarted)
        {
            return;
        }

        _isStarted = true;
        Window.Resumed += async (_, _) =>
        {
            _isHidden = false;
            ShowNewStamp();
            await StartTrackingAsync();
        };
        Window.Stopped += (_, _) =>
        {
            _isHidden = true;
            if (!LocationTracker.WorksWhenHidden || !AppSettings.AutoPlay)
            {
                _tracker.Stop();
            }
        };
        Connectivity.ConnectivityChanged += (_, _) => Dispatcher.Dispatch(OnConnectivityChanged);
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

        _links.Listen(poiId => _ = PlayScannedAsync(poiId));
        await StartTrackingAsync();
        await DownloadAsync();
        Dispatcher.StartTimer(DownloadInterval, () =>
        {
            _ = DownloadAsync();
            return true;
        });
    }

    // ----- Places -----

    /// <summary>Waits for the download in progress instead of starting a second one.</summary>
    private Task DownloadAsync() => _download.IsCompleted ? _download = DownloadNowAsync() : _download;

    private async Task DownloadNowAsync()
    {
        var pois = await _store.DownloadAsync();
        _downloadFailed = pois is null;
        ShowConnection();

        if (pois is not null)
        {
            await _tours.DownloadAsync();
            ShowPlaces(pois);
            ShowLocation();
            await _logs.SendPendingAsync();
        }
    }

    private void OnConnectivityChanged()
    {
        ShowConnection();
        if (_downloadFailed && IsOnline)
        {
            _ = DownloadAsync();
        }
    }

    private void ShowConnection()
    {
        if (!IsOnline)
        {
            OfflineNotice.Show(AppText.NoInternet);
        }
        else
        {
            OfflineNotice.Show(_downloadFailed ? AppText.ServerUnreachable : null, AppText.Retry);
        }
    }

    private static bool IsOnline => Connectivity.NetworkAccess == NetworkAccess.Internet;

    private async void OnRetryClicked(object? sender, EventArgs e)
    {
        OfflineNotice.Show(null);
        await DownloadAsync();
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
        _map.ShowRoute(walk?.Stops ?? []);
        _map.ShowPlaces(_items.Select(item => item.Poi), _player.Current?.Id);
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
        // A double tap must not open the place twice.
        if (Navigation.ModalStack.Count == 0)
        {
            var distance = _items.FirstOrDefault(item => item.Poi.Id == poi.Id)?.DistanceMeters;
            await Navigation.PushModalAsync(new PlacePage(poi, distance, _player, _tracker, _stamps, PlayAsync));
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
        // The first position can be an old one from another part of the city; the map follows when it is corrected.
        var isNewArea = _position is null
            || GeoDistance.Meters(_position.Latitude, _position.Longitude, position.Latitude, position.Longitude) > JumpMeters;
        _position = position;
        RecenterButton.IsVisible = true;
        _map.ShowVisitor(position.Latitude, position.Longitude);
        if (isNewArea)
        {
            _map.CenterOn(position.Latitude, position.Longitude);
        }

        RefreshPlaces();
        ShowLocation();
        ForgetNextAfterLeaving(position);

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

    private void OnTrackingChanged()
    {
        if (_tracker.State == TrackingState.NeedsGps)
        {
            // The visitor walks on unseen, so the last position is soon wrong.
            _position = null;
            RecenterButton.IsVisible = false;
            _map.HideVisitor();
            RefreshPlaces();
        }

        ShowLocation();
    }

    private void ShowLocation()
    {
        var nearest = _items.MinBy(item => item.DistanceMeters ?? double.MaxValue);

        LocationLabel.Text = _tracker.State switch
        {
            TrackingState.NeedsPermission or TrackingState.NeedsGps => AppText.UnknownLocation,
            _ when _position is null => AppText.FindingLocation,
            _ when _position.AccuracyMeters > AutoPlayRule.WorstUsableAccuracyMeters => AppText.WeakGps,
            _ when nearest?.DistanceMeters is { } meters => AppText.Nearest(nearest.Name, PoiListItem.FormatDistance(meters)),
            _ => string.Empty
        };

        switch (_tracker.State)
        {
            case TrackingState.NeedsPermission:
                LocationNotice.Show(AppText.NeedPermission, AppText.Allow);
                break;
            case TrackingState.NeedsGps:
                LocationNotice.Show(AppText.GpsIsOff, AppText.TurnOn);
                break;
            default:
                LocationNotice.Show(null);
                break;
        }
    }

    private async void OnLocationClicked(object? sender, EventArgs e)
    {
        if (_tracker.State == TrackingState.NeedsGps)
        {
            LocationTracker.OpenGpsSettings();
            return;
        }

        if (!await LocationTracker.RequestPermissionAsync())
        {
            // The phone stops showing the question after a refusal or two; only its settings can change that.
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
        ShowAutoPlay();
        KeepScreenOn();
    }

    private void ShowAutoPlay() => AutoPlayHint.Text = AppSettings.AutoPlay ? AppText.AutoPlayOn : AppText.AutoPlayOff;

    /// <summary>Where the position is only reported while the app is on screen, the screen must not turn off.</summary>
    private static void KeepScreenOn() =>
        DeviceDisplay.Current.KeepScreenOn = AppSettings.AutoPlay && !LocationTracker.WorksWhenHidden;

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

    private Task PlayAsync(PoiDto poi, int storyIndex) => PlayAsync(poi, TriggerTypes.Manual, storyIndex);

    private async Task PlayAsync(PoiDto poi, string triggerType, int? storyIndex = null)
    {
        _autoPlay.MarkPlayed(poi.Id, DateTimeOffset.UtcNow);
        await _player.PlayAsync(poi, triggerType, storyIndex);
    }

    private void ShowPlayer()
    {
        var current = _player.Current;
        ShowPlayerBar();

        var noVoice = _player.MissingVoice is { } language ? AppText.NoVoice(language) : null;
        VoiceNotice.Show(noVoice, AppText.Download);
        PlayerNotice.Show(_player.Error == noVoice ? null : _player.Error);

        RefreshPlaces();
        _map.ShowPlaces(_items.Select(item => item.Poi), current?.Id);
    }

    /// <summary>What is being told, or the next story to go on with.</summary>
    private void ShowPlayerBar()
    {
        var isPlaying = _player.Current is not null;
        var (poi, index) = isPlaying ? (_player.Current, _player.StoryIndex) : _player.Next ?? (null, 0);
        PlayerBar.IsVisible = poi is not null;
        if (poi is null)
        {
            return;
        }

        var stories = Story.Of(poi, AppSettings.Language ?? Languages.Vietnamese);
        index = Math.Min(index, stories.Count - 1);
        var status = isPlaying ? AppText.Playing : AppText.ListenOn;

        PlayerIcon.Text = isPlaying ? Controls.Icons.Speaking : Controls.Icons.Headphones;
        PlayerStatus.Text = stories.Count > 1 ? $"{status} • {poi.Name} • {index + 1}/{stories.Count}" : status;
        PlayerTitle.Text = stories[index].Title.Length > 0 ? stories[index].Title : poi.Name;
        StopButton.Text = isPlaying ? AppText.Stop : AppText.Listen;
    }

    private void ForgetNextAfterLeaving(Position position)
    {
        const double marginMeters = 50;
        if (_player.Next is { Poi: var poi }
            && GeoDistance.Meters(position.Latitude, position.Longitude, poi.Latitude, poi.Longitude) > poi.TriggerRadiusMeters + marginMeters)
        {
            _player.ForgetNext();
        }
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
            await PlayAsync(item.Poi, TriggerTypes.Manual);
        }
    }

    private async void OnPlayerButtonClicked(object? sender, EventArgs e)
    {
        if (_player.Current is null && _player.Next is var (poi, storyIndex))
        {
            await PlayAsync(poi, storyIndex);
        }
        else
        {
            _player.Stop();
        }
    }

    private async void OnPlayerTapped(object? sender, TappedEventArgs e)
    {
        if ((_player.Current ?? _player.Next?.Poi) is { } poi)
        {
            await ShowPlaceAsync(poi);
        }
    }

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
        ScanButton.Text = AppText.Scan;
        AutoPlayLabel.Text = AppText.AutoPlay;
        SearchEntry.Placeholder = AppText.Search;
        EmptyLabel.Text = AppText.NoPlaces;
        _ = ShowStampCountAsync();
        SemanticProperties.SetDescription(LanguageButton, AppText.ChooseLanguage);
        SemanticProperties.SetDescription(RecenterButton, AppText.MyLocation);
        ShowAutoPlay();
        ShowLocation();
        ShowConnection();
        ShowPlayer();
    }
}
