using GeoGuide.Mobile.Controls;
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

    /// <summary>The server sleeps when nobody uses it and needs up to a minute to wake up. Only then is it worth a notice.</summary>
    private const int QuietDownloadFailures = 3;
    private static readonly TimeSpan DownloadRetryDelay = TimeSpan.FromSeconds(15);

    /// <summary>A voice keeps downloading after the visitor has come back to the app.</summary>
    private static readonly TimeSpan VoiceCheckInterval = TimeSpan.FromSeconds(10);

    /// <summary>Nobody walks this far between two positions, which are about 3 seconds apart.</summary>
    private const double JumpMeters = 500;

    /// <summary>Farther than this from every place, the best-known places come first instead of the nearest.</summary>
    private const double FarMeters = 3000;

    private readonly PoiStore _store;
    private readonly PlaybackLogQueue _logs;
    private readonly LocationTracker _tracker;
    private readonly AutoPlayRule _autoPlay;
    private readonly NarrationPlayer _player;
    private readonly PhoneVoice _voice;
    private readonly TourGuide _tours;
    private readonly PlaceLinkInbox _links;
    private readonly StampBook _stamps;
    private readonly TourDirections _directions = new();
    private readonly PoiMap _map;

    private IReadOnlyList<PoiDto> _pois = [];
    private IReadOnlyList<PoiListItem> _items = [];
    private Position? _position;
    private Task _download = Task.CompletedTask;
    private int _failedDownloads;
    private Guid? _shownTourId;
    private Guid? _lastPlayedId;
    private int _shownCard;
    private bool _isStarted;
    private bool _isHidden;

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
        _map = new PoiMap(MapView, TourBar);

        AutoPlaySwitch.IsToggled = AppSettings.AutoPlay;
        ApplyLanguage();

        _map.PlaceTapped += (_, poi) => ShowCard(poi);
        _tracker.Updated += (_, position) => OnPosition(position);
        _tracker.StateChanged += (_, _) => OnTrackingChanged();
        _player.Changed += (_, _) => ShowPlayer();
        _player.Changed += (_, _) => MarkStopVisited();
        _tours.Changed += (_, _) => OnTourChanged();
        TourBar.ListenRequested += async (_, _) => await ListenToTourAsync();
        TourBar.DirectionRequested += (_, _) => SayDirectionAgain();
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
            await FollowVisitorAsync();
        };
        Window.Stopped += async (_, _) =>
        {
            _isHidden = true;
            if (!AppSettings.AutoPlay)
            {
                await FollowVisitorAsync();
            }
        };
        Connectivity.ConnectivityChanged += (_, _) => Dispatcher.Dispatch(OnConnectivityChanged);

        _ = LoadStreetsAsync();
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
        _failedDownloads = pois is null ? _failedDownloads + 1 : 0;
        ShowConnection();
        if (_failedDownloads is > 0 and <= QuietDownloadFailures)
        {
            Dispatcher.DispatchDelayed(DownloadRetryDelay, () => _ = DownloadAsync());
        }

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
        if (_failedDownloads > 0 && IsOnline)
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
            OfflineNotice.Show(_failedDownloads > QuietDownloadFailures ? AppText.ServerUnreachable : null, AppText.Retry);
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

        _ = ShowHeardAsync();
        RefreshPlaces();
        _map.ShowRoute(walk?.Stops ?? [], _directions.Streets);
        ShowPins();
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

        // Replacing the cards brings the first one back, so leave them alone while the visitor looks at another one.
        var sorted = Sorted().ToList();
        var shown = Cards.ItemsSource as List<PoiListItem>;
        var isSameTour = shown is not null && shown.Count == sorted.Count && !shown.Except(sorted).Any();
        if (!isSameTour || (_shownCard == 0 && !shown!.SequenceEqual(sorted)))
        {
            _shownCard = 0;
            Cards.ItemsSource = sorted;
            ShowPins();
        }

        TourBar.Show(_tours, _position, CanListenFromHere, _directions, _player.IsAudible);
    }

    /// <summary>False for someone at home or in another city, and while the position is unknown.</summary>
    private bool IsNearPlaces => _items.Min(item => item.DistanceMeters) < FarMeters;

    /// <summary>Nearest first; on a tour, the stops still to visit in walking order.</summary>
    private IEnumerable<PoiListItem> Sorted() => _items
        .OrderBy(item => item.IsVisited)
        .ThenBy(item => item.StopNumber ?? 0)
        .ThenBy(item => IsNearPlaces ? item.DistanceMeters ?? 0 : 0)
        .ThenBy(item => item.Poi.Priority);

    private void ShowPins() => _map.ShowPlaces(_items, _player.Current?.Id, CardAt(_shownCard)?.Poi.Id);

    private async Task ShowHeardAsync()
    {
        var heard = await _stamps.GetHeardStoriesAsync();
        foreach (var item in _items)
        {
            item.ShowStories(heard);
        }

        ShowPins();
    }

    private PoiListItem? CardAt(int index) => (Cards.ItemsSource as List<PoiListItem>)?.ElementAtOrDefault(index);

    /// <summary>The map moves to the place whose card the visitor swiped to.</summary>
    private void OnCardsScrolled(object? sender, ItemsViewScrolledEventArgs e)
    {
        if (e.CenterItemIndex != _shownCard && CardAt(e.CenterItemIndex) is { } item)
        {
            _shownCard = e.CenterItemIndex;
            _map.MoveTo(item.Poi.Latitude, item.Poi.Longitude);
            ShowPins();
        }
    }

    private void ShowCard(PoiDto poi)
    {
        if ((Cards.ItemsSource as List<PoiListItem>)?.FindIndex(item => item.Poi.Id == poi.Id) is { } index and >= 0)
        {
            Cards.ScrollTo(index, position: ScrollToPosition.Center, animate: !Motion.IsReduced);
        }
    }

    private async void OnAllClicked(object? sender, EventArgs e)
    {
        if (Navigation.ModalStack.Count == 0)
        {
            await Navigation.PushModalAsync(new PlacesPage(Sorted().ToList(), item => ShowPlaceAsync(item.Poi), TogglePlayingAsync));
        }
    }

    private async Task ShowPlaceAsync(PoiDto poi)
    {
        // A double tap must not open the place twice.
        if (Navigation.ModalStack.LastOrDefault() is null or PlacesPage)
        {
            var distance = _items.FirstOrDefault(item => item.Poi.Id == poi.Id)?.DistanceMeters;
            await Navigation.PushModalAsync(new StoryPage(poi, distance, _player, _tracker, _stamps));
        }
    }

    // ----- Tour -----

    /// <summary>The streets take a moment to load; until then a tour is led by direction and distance.</summary>
    private async Task LoadStreetsAsync()
    {
        _directions.Streets = _tours.Streets = await Task.Run(async () =>
        {
            await using var file = await FileSystem.OpenAppPackageFileAsync("streets.json");
            return StreetMap.Load(file);
        });
        _map.ShowRoute(_tours.Walk?.Stops ?? [], _directions.Streets);
    }

    private void OnTourChanged()
    {
        if (_tours.Walk?.Tour.Id == _shownTourId)
        {
            RefreshPlaces();
            return;
        }

        _directions.Reset();
        _map.ShowWay([]);

        // A stop that was being read starts again as part of the tour.
        _player.Stop();
        AutoPlaySwitch.IsToggled = AppSettings.AutoPlay;
        ShowPlaces(_pois);
        if (_tours.Walk is not null)
        {
            _map.ZoomTo(_tours.Walk.Stops);
        }
    }

    private void SayDirectionAgain()
    {
        if (_directions.Again() is { } cue)
        {
            _ = _player.SayAsync(AppText.Spoken(cue), AppSettings.Language ?? Languages.Vietnamese);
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

    /// <summary>With the app hidden, the position is only of use for reading aloud.</summary>
    private async Task FollowVisitorAsync()
    {
        if (_isHidden && !AppSettings.AutoPlay)
        {
            _tracker.Stop();
        }
        else
        {
            await StartTrackingAsync();
        }
    }

    private void OnPosition(Position position)
    {
        // The first position can be an old one from another part of the city; the map follows when it is corrected.
        var isNewArea = _position is null
            || GeoDistance.Meters(_position.Latitude, _position.Longitude, position.Latitude, position.Longitude) > JumpMeters;
        _position = position;
        RecenterButton.IsVisible = true;
        _map.ShowVisitor(position.Latitude, position.Longitude);

        // While something is read aloud the way is still followed, but not told.
        var canLead = AppSettings.AutoPlay && !_player.IsAudible && !_isListeningToTour;
        var cue = _tours.Walk is { } walk
            ? _directions.Update(walk.Next, position.Latitude, position.Longitude, position.AccuracyMeters, DateTimeOffset.UtcNow, canLead)
            : null;
        _map.ShowWay(_directions.Remaining);
        RefreshPlaces();
        if (isNewArea)
        {
            ShowArea(position);
        }

        ShowLocation();
        ForgetNextAfterLeaving(position);

        // A narration in progress is never interrupted by another place; the visitor hears that one afterwards.
        var next = _autoPlay.Update(
            _items.Select(item => item.Poi),
            position.Latitude,
            position.Longitude,
            position.AccuracyMeters,
            DateTimeOffset.UtcNow,
            canPlay: poi => AppSettings.AutoPlay && _player.Current is null && _player.CanPlay(poi) && _directions.MayTellAbout(poi),
            arrivedAt: _directions.ArrivedAt);

        if (next is not null)
        {
            _ = PlayNearbyAsync(next);
        }
        else if (cue is not null)
        {
            _ = _player.SayAsync(AppText.Spoken(cue), AppSettings.Language ?? Languages.Vietnamese);
        }
    }

    /// <summary>Around the visitor, but from far away that map would be empty, so it stays with the places.</summary>
    private void ShowArea(Position position)
    {
        if (IsNearPlaces)
        {
            _map.CenterOn(position.Latitude, position.Longitude);
        }
        else if (_tours.Walk is null && CardAt(_shownCard) is { } card)
        {
            _map.CenterOn(card.Poi.Latitude, card.Poi.Longitude);
        }
    }

    private async Task PlayNearbyAsync(PoiDto poi)
    {
        await _player.PlayAsync(poi, TriggerTypes.Gps);
        if (_player.Current is null && _player.Error is not null)
        {
            _autoPlay.MarkFailed(poi.Id);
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

        if (AutoPlaySwitch.IsToggled && !AppSettings.AutoPlay)
        {
            // Stopped from the notification.
            _player.Stop();
            AutoPlaySwitch.IsToggled = false;
        }
    }

    private void ShowLocation()
    {
        var nearest = _items.MinBy(item => item.DistanceMeters ?? double.MaxValue);

        // A long name gives way to the distance behind it; a sentence reads better from its start.
        LocationLabel.LineBreakMode = _position is null ? LineBreakMode.TailTruncation : LineBreakMode.MiddleTruncation;
        LocationLabel.Text = _tracker.State switch
        {
            TrackingState.NeedsPermission or TrackingState.NeedsGps => AppText.UnknownLocation,
            _ when _position is null => AppText.FindingLocation,
            _ when _position.AccuracyMeters > AutoPlayRule.WorstUsableAccuracyMeters => AppText.WeakGps,
            _ when nearest?.DistanceMeters is { } meters => AppText.Nearest(nearest.Poi.Name, PoiListItem.FormatDistance(meters)),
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

    private async void OnAutoPlayToggled(object? sender, ToggledEventArgs e)
    {
        AppSettings.AutoPlay = e.Value;
        ShowAutoPlay();

        // The switch is also set while the page is being built, before it wants positions.
        if (_isStarted)
        {
            await FollowVisitorAsync();
        }
    }

    private void ShowAutoPlay() => AutoPlayHint.Text = AppSettings.AutoPlay ? AppText.AutoPlayOn : AppText.AutoPlayOff;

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

    private void ShowPlayer()
    {
        var current = _player.Current;
        ShowPlayerBar();

        var noVoice = _player.MissingVoice is { } language ? AppText.NoVoice(language) : null;
        VoiceNotice.Show(noVoice, AppText.Download);
        PlayerNotice.Show(_player.Error == noVoice ? null : _player.Error);

        RefreshPlaces();
        _ = ShowHeardAsync();
        ShowPlayingCard();
    }

    /// <summary>The cards follow a place that starts, for example after its QR code was scanned. On a tour they keep to the next stop.</summary>
    private void ShowPlayingCard()
    {
        if (_player.Current is { } poi && poi.Id != _lastPlayedId && _tours.Walk is null)
        {
            ShowCard(poi);
        }

        _lastPlayedId = _player.Current?.Id;
    }

    /// <summary>What is being told, or the next story to go on with.</summary>
    private void ShowPlayerBar()
    {
        var isPlaying = _player.Current is not null;
        var (poi, index) = isPlaying ? (_player.Current, _player.StoryIndex) : _player.Next ?? (null, 0);
        if (poi is not null && !PlayerBar.IsVisible)
        {
            _ = Motion.RiseAsync(PlayerBar);
        }

        PlayerBar.IsVisible = poi is not null;
        PlayerWave.IsActive = isPlaying;
        if (poi is null)
        {
            return;
        }

        var stories = Story.Of(poi, AppSettings.Language ?? Languages.Vietnamese);
        index = Math.Min(index, stories.Count - 1);
        var status = isPlaying ? AppText.Playing : AppText.ListenOn;


        // The language can change while a place is being read.
        var name = FindPlace(poi.Id)?.Name ?? poi.Name;
        PlayerStatus.Text = stories.Count > 1 ? $"{status} • {name} • {index + 1}/{stories.Count}" : status;
        PlayerTitle.Text = stories[index].Title.Length > 0 ? stories[index].Title : name;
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

    private async void OnPlayClicked(object? sender, EventArgs e) => await TogglePlayingAsync((PoiListItem)((Button)sender!).BindingContext);

    private async Task TogglePlayingAsync(PoiListItem item)
    {
        if (item.IsPlaying)
        {
            _player.Stop();
        }
        else
        {
            await _player.PlayAsync(item.Poi, TriggerTypes.Manual);
        }
    }

    private async void OnPlayerButtonClicked(object? sender, EventArgs e)
    {
        if (_player.Current is null && _player.Next is var (poi, storyIndex))
        {
            await _player.PlayAsync(poi, TriggerTypes.Manual, storyIndex);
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

    private async void OnCardTapped(object? sender, TappedEventArgs e) =>
        await ShowPlaceAsync(((PoiListItem)((Border)sender!).BindingContext).Poi);

    // ----- Language -----

    private async void OnLanguageClicked(object? sender, EventArgs e)
    {
        var choice = await DisplayActionSheetAsync(AppText.ChooseLanguage, AppText.Cancel, null, "Tiếng Việt", "English");
        if (choice is "Tiếng Việt" or "English")
        {
            AppSettings.Language = choice == "English" ? Languages.English : Languages.Vietnamese;
            ApplyLanguage();

            // The names are in the language too.
            await _tours.LoadSavedAsync();
            ShowPlaces(await _store.LoadSavedAsync());
            ShowPlayerBar();
            ShowLocation();
            await CheckVoicesAsync();
        }
    }

    private void ApplyLanguage()
    {
        LanguageButton.Text = AppSettings.Language == Languages.English ? "EN" : "VI";
        ScanButton.Text = AppText.Scan;
        AutoPlayLabel.Text = AppText.AutoPlay;
        AllButton.Text = AppText.SeeAll;
        LoadingLabel.Text = AppText.LoadingPlaces;
        _ = ShowStampCountAsync();
        SemanticProperties.SetDescription(LanguageButton, AppText.ChooseLanguage);
        SemanticProperties.SetDescription(RecenterButton, AppText.MyLocation);
        ShowAutoPlay();
        ShowLocation();
        ShowConnection();
        ShowPlayer();
    }
}
