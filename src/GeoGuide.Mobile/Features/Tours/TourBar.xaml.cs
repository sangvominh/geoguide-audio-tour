using GeoGuide.Mobile.Features.Location;
using GeoGuide.Mobile.Features.Map;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Tours;

/// <summary>Sits on the map: opens the list of tours, or shows where to go next on the current one.</summary>
public partial class TourBar : ContentView
{
    private TourGuide? _guide;
    private Position? _position;

    public TourBar()
    {
        InitializeComponent();
        IsVisible = false;
    }

    /// <summary>The visitor wants to hear the stops one after another without walking.</summary>
    public event EventHandler? ListenRequested;

    /// <param name="canListenFromHere">The visitor is not where the tour is.</param>
    public void Show(TourGuide guide, Position? position, bool canListenFromHere)
    {
        _guide = guide;
        _position = position;
        var walk = guide.Walk;

        IsVisible = walk is not null || guide.HasPlaces;
        ChooseButton.IsVisible = walk is null;
        WalkPanel.IsVisible = walk is not null;
        ChooseButton.Text = AppText.Tours;
        SkipButton.Text = AppText.SkipStop;
        EndButton.Text = AppText.EndTour;

        if (walk is null)
        {
            return;
        }

        TourLabel.Text = walk.Tour.Name;
        SkipButton.IsVisible = walk.Next is not null;
        ListenButton.Text = AppText.ListenFromHere;
        ListenButton.IsVisible = canListenFromHere && walk.Next is not null;
        NextLabel.Text = walk.Next is { } next
            ? AppText.NextStop(walk.NumberOf(next), walk.Stops.Count, next.Name) + DistanceTo(next, position)
            : AppText.TourFinished;
    }

    private static string DistanceTo(PoiDto stop, Position? position) => position is null
        ? string.Empty
        : $" ({PoiListItem.FormatDistance(GeoDistance.Meters(position.Latitude, position.Longitude, stop.Latitude, stop.Longitude))})";

    private async void OnChooseClicked(object? sender, EventArgs e)
    {
        // A second tap while the page opens must not open it twice.
        if (_guide is not null && Navigation.ModalStack.Count == 0)
        {
            await Navigation.PushModalAsync(new ToursPage(_guide, () => _position));
        }
    }

    private void OnListenClicked(object? sender, EventArgs e) => ListenRequested?.Invoke(this, EventArgs.Empty);

    private void OnSkipClicked(object? sender, EventArgs e)
    {
        if (_guide?.Walk?.Next is { } next)
        {
            _guide.MarkDone(next.Id);
        }
    }

    private async void OnEndClicked(object? sender, EventArgs e)
    {
        if (_guide?.Walk is not { } walk)
        {
            return;
        }

        if (walk.Next is null
            || await Window.Page!.DisplayAlertAsync(walk.Tour.Name, AppText.EndTourQuestion, AppText.EndTour, AppText.Cancel))
        {
            _guide.End();
        }
    }
}
