using GeoGuide.Mobile.Features.Location;
using GeoGuide.Mobile.Features.Map;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Tours;

/// <summary>The list of tours, and a tour made from the time the visitor has. Starting one returns to the map.</summary>
public partial class ToursPage : ContentPage
{
    private static readonly int[] TimeChoices = [30, 45, 90];

    /// <summary>Beyond this, nobody walks to the start.</summary>
    private const double FarMeters = 3000;

    private readonly TourGuide _guide;
    private readonly Func<Position?> _position;
    private readonly IReadOnlyList<TourListItem> _tours;

    /// <param name="position">Asked again for every choice, because the visitor may walk on while this page is open.</param>
    public ToursPage(TourGuide guide, Func<Position?> position)
    {
        InitializeComponent();
        _guide = guide;
        _position = position;
        TitleLabel.Text = AppText.Tours;
        SemanticProperties.SetDescription(CloseButton, AppText.Back);
        TimeLabel.Text = AppText.HowMuchTime;
        TimeHint.Text = AppText.HowMuchTimeHint;
        foreach (var (button, minutes) in TimeButtons.Children.Cast<Button>().Zip(TimeChoices))
        {
            button.Text = AppText.Minutes(minutes);
            button.CommandParameter = minutes;
        }

        // The tour that starts nearest comes first. Far from every tour, the order of the server says more.
        var here = position();
        _tours = guide.Available
            .Select(item => new TourListItem(item.Tour, item.Stops, guide.Streets) { StartMeters = MetersTo(here, item.Stops[0]) })
            .OrderBy(item => item.StartMeters ?? double.MaxValue)
            .ToList();
        TourList.ItemsSource = _tours;
    }

    private void OnTimeClicked(object? sender, EventArgs e)
    {
        var chosen = (Button)sender!;
        foreach (var button in TimeButtons.Children.Cast<Button>())
        {
            button.BackgroundColor = Shade(button == chosen ? "Primary" : "PrimarySoft");
            button.TextColor = Shade(button == chosen ? "OnBrand" : "Primary");
        }

        var minutes = (int)chosen.CommandParameter;
        var position = _position();
        if (position is null || position.AccuracyMeters > AutoPlayRule.WorstUsableAccuracyMeters)
        {
            ShowNoTour(AppText.PositionNeeded);
        }
        else if (_guide.Plan(position, minutes) is { } plan)
        {
            NoTourLabel.IsVisible = false;
            TourList.ItemsSource = _tours.Prepend(new TourListItem(plan, minutes)).ToList();
        }
        else
        {
            var enough = TimeChoices.FirstOrDefault(choice => choice > minutes && _guide.Plan(position, choice) is not null);
            ShowNoTour(enough > 0 ? AppText.NeedsMoreTime(minutes, enough) : TooFar(position));
        }
    }

    private void ShowNoTour(string reason)
    {
        NoTourLabel.Text = reason;
        NoTourLabel.IsVisible = true;
        TourList.ItemsSource = _tours;
    }

    private static double? MetersTo(Position? here, PoiDto start) =>
        here is not null && GeoDistance.Meters(here.Latitude, here.Longitude, start.Latitude, start.Longitude) is var meters and < FarMeters ? meters : null;

    private string TooFar(Position position)
    {
        var nearest = _guide.NearestTo(position);
        return AppText.TooFarForTour(nearest.Name, PoiListItem.FormatDistance(
            GeoDistance.Meters(position.Latitude, position.Longitude, nearest.Latitude, nearest.Longitude)));
    }

    private static Color Shade(string name) => (Color)Application.Current!.Resources[name];

    private async void OnStartClicked(object? sender, EventArgs e)
    {
        IsEnabled = false;
        _guide.Start(((TourListItem)((Button)sender!).BindingContext).Tour);
        await Navigation.PopModalAsync();
    }

    private async void OnCloseClicked(object? sender, EventArgs e)
    {
        IsEnabled = false;
        await Navigation.PopModalAsync();
    }
}

/// <summary>One card in the list of tours.</summary>
public sealed class TourListItem(TourDto tour, IReadOnlyList<PoiDto> stops, StreetMap? streets = null)
{
    /// <summary>A tour made for this visitor.</summary>
    public TourListItem(TourPlan plan, int minutes)
        : this(
            new TourDto
            {
                Id = Guid.NewGuid(),
                Name = AppText.BuiltTour(minutes),
                Description = Times(plan),
                PoiIds = plan.Stops.Select(stop => stop.Id).ToList()
            },
            plan.Stops)
    {
        Details = AppText.BuiltTourLength(plan.Stops.Count, WholeMinutes(plan.Total));
    }

    public TourDto Tour { get; } = tour;

    public string Name => Tour.Name;

    public string Description => Tour.Description;

    public bool HasDescription => !string.IsNullOrWhiteSpace(Tour.Description);

    public string Details { get; } =
        AppText.TourLength(stops.Count, PoiListItem.FormatDistance(TourWalk.LengthMeters(stops, streets)));

    private const double HereMeters = 50;

    /// <summary>From the visitor to the first stop; null when that is unknown or too far to walk.</summary>
    public double? StartMeters { get; init; }

    public bool HasStart => StartMeters is not null;

    public string Start => StartMeters switch
    {
        null => string.Empty,
        < HereMeters => AppText.FirstStopHere,
        { } meters => AppText.FirstStopAway(PoiListItem.FormatDistance(meters))
    };

    public IReadOnlyList<PoiListItem> Stops { get; } = stops.Select((stop, i) => new PoiListItem(stop, i + 1)).ToList();

    /// <summary>The place at the top of the card: the last one with a photo, because the first one is on the map already.</summary>
    public PoiListItem Highlight => Stops.LastOrDefault(stop => stop.HasPhoto) ?? Stops[0];

    public string StartText => AppText.StartTour;

    /// <summary>Walking gets what rounding leaves, so the parts add up to the total on the card.</summary>
    private static string Times(TourPlan plan)
    {
        var listening = WholeMinutes(plan.Listening);
        var lookingAround = WholeMinutes(plan.LookingAround);
        return AppText.BuiltTourTimes(
            WholeMinutes(plan.Total) - listening - lookingAround,
            PoiListItem.FormatDistance(plan.WalkMeters),
            listening,
            lookingAround);
    }

    private static int WholeMinutes(TimeSpan time) => (int)Math.Ceiling(time.TotalMinutes);
}
