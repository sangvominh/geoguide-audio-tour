using GeoGuide.Mobile.Features.Location;
using GeoGuide.Mobile.Features.Sync;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Tours;

/// <summary>
/// Knows the tours and leads the visitor along the chosen one.
/// The progress is kept on the phone, so the tour goes on after the app was closed.
/// </summary>
public sealed class TourGuide(TourStore store, AutoPlayRule autoPlay)
{
    private IReadOnlyList<TourDto> _tours = [];
    private IReadOnlyList<PoiDto> _pois = [];

    /// <summary>Raised on the main thread when the visitor starts, continues or ends a tour.</summary>
    public event EventHandler? Changed;

    /// <summary>Null when the visitor is not on a tour.</summary>
    public TourWalk? Walk { get; private set; }

    /// <summary>Tours that can be started, with their stops.</summary>
    public IReadOnlyList<(TourDto Tour, IReadOnlyList<PoiDto> Stops)> Available => _tours
        .Select(tour => (tour, TourWalk.StopsOf(tour, _pois)))
        .Where(item => item.Item2.Count > 0)
        .ToList();

    /// <summary>Null until they are loaded.</summary>
    public StreetMap? Streets { get; set; }

    /// <summary>False until the app has places to lead to.</summary>
    public bool HasPlaces => _pois.Count > 0;

    /// <summary>Makes a tour from where the visitor stands. Null when no two places can be reached in time.</summary>
    public TourPlan? Plan(Position position, int minutes) => TourPlanner.Plan(
        position.Latitude, position.Longitude, _pois, AppSettings.Language ?? Languages.Vietnamese, TimeSpan.FromMinutes(minutes), Streets);

    public PoiDto NearestTo(Position position) =>
        _pois.MinBy(poi => GeoDistance.Meters(position.Latitude, position.Longitude, poi.Latitude, poi.Longitude))!;

    public async Task LoadSavedAsync() => _tours = await store.LoadSavedAsync();

    public async Task DownloadAsync() => _tours = await store.DownloadAsync() ?? _tours;

    /// <summary>Call after the places or the tours were loaded.</summary>
    public void UsePlaces(IReadOnlyList<PoiDto> pois)
    {
        _pois = pois;

        // A tour taken off the server can still be finished by a visitor who is on it.
        var tour = _tours.Append(AppSettings.BuiltTour).FirstOrDefault(t => t?.Id == AppSettings.TourId) ?? Walk?.Tour;
        Walk = tour is null ? null : new TourWalk(tour, pois, AppSettings.TourDone);
        if (Walk?.Stops.Count == 0)
        {
            Walk = null;
        }
    }

    public void Start(TourDto tour)
    {
        Walk = new TourWalk(tour, _pois);
        autoPlay.Forget(tour.PoiIds);

        // Reading aloud at every stop is what a tour is for. The visitor can still switch it off.
        AppSettings.AutoPlay = true;
        AppSettings.BuiltTour = _tours.Contains(tour) ? null : tour;
        SaveAndNotify();
    }

    public void MarkDone(Guid poiId)
    {
        if (Walk?.MarkDone(poiId) == true)
        {
            SaveAndNotify();
        }
    }

    public void End()
    {
        Walk = null;
        SaveAndNotify();
    }

    private void SaveAndNotify()
    {
        AppSettings.TourId = Walk?.Tour.Id;
        AppSettings.TourDone = Walk?.Done ?? [];
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
