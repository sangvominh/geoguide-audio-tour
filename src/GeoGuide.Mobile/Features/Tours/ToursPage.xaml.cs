using GeoGuide.Mobile.Features.Map;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Tours;

/// <summary>The list of tours. Starting one returns to the map.</summary>
public partial class ToursPage : ContentPage
{
    private readonly TourGuide _guide;

    public ToursPage(TourGuide guide)
    {
        InitializeComponent();
        _guide = guide;
        TitleLabel.Text = AppText.Tours;
        SemanticProperties.SetDescription(CloseButton, AppText.Back);
        TourList.ItemsSource = guide.Available.Select(item => new TourListItem(item.Tour, item.Stops)).ToList();
    }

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
public sealed class TourListItem(TourDto tour, IReadOnlyList<PoiDto> stops)
{
    public TourDto Tour { get; } = tour;

    public string Name => Tour.Name;

    public string Description => Tour.Description;

    public bool HasDescription => !string.IsNullOrWhiteSpace(Tour.Description);

    public string Details { get; } =
        AppText.TourLength(stops.Count, PoiListItem.FormatDistance(TourWalk.LengthMeters(stops)));

    public string StopNames { get; } = string.Join('\n', stops.Select((stop, i) => $"{i + 1}. {stop.Name}"));

    public string StartText => AppText.StartTour;
}
