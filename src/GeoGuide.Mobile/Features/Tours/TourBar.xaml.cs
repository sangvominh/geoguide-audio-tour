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

    /// <summary>The visitor did not hear the last direction.</summary>
    public event EventHandler? DirectionRequested;

    /// <param name="canListenFromHere">The visitor is not where the tour is.</param>
    /// <param name="directions">What to do next on the street, if the way is known.</param>
    /// <param name="isReading">Nothing else can be said while a story or a direction is read aloud.</param>
    public void Show(TourGuide guide, Position? position, bool canListenFromHere, TourDirections directions, bool isReading)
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
        var way = walk.Next is null ? null : directions.Ahead;
        WayPanel.IsVisible = way is not null;
        if (way is not null)
        {
            WayLabel.Text = AppText.OnScreen(way);
            AgainButton.IsEnabled = !isReading;
            AgainButton.Opacity = isReading ? 0.4 : 1;
            SemanticProperties.SetDescription(AgainButton, AppText.HearDirectionAgain);
            WayArrow.Rotation = way.Turn?.Side switch
            {
                TurnSide.Left => -90,
                TurnSide.Right => 90,
                TurnSide.SlightLeft => -45,
                TurnSide.SlightRight => 45,
                TurnSide.Back => 180,
                _ => 0
            };
        }

        SkipButton.IsVisible = walk.Next is not null;
        ListenButton.Text = AppText.ListenFromHere;
        ListenButton.IsVisible = canListenFromHere && walk.Next is not null;
        NextLabel.Text = walk.Next is { } next
            ? AppText.NextStop(walk.NumberOf(next), walk.Stops.Count, next.Name) + DistanceTo(next, position, directions.MetersToStop)
            : AppText.TourFinished;
    }

    private static string DistanceTo(PoiDto stop, Position? position, double? walk) => position is null
        ? string.Empty
        : $" ({PoiListItem.FormatDistance(walk ?? GeoDistance.Meters(position.Latitude, position.Longitude, stop.Latitude, stop.Longitude))})";

    private async void OnChooseClicked(object? sender, EventArgs e)
    {
        // A second tap while the page opens must not open it twice.
        if (_guide is not null && Navigation.ModalStack.Count == 0)
        {
            await Navigation.PushModalAsync(new ToursPage(_guide, () => _position));
        }
    }

    private void OnListenClicked(object? sender, EventArgs e) => ListenRequested?.Invoke(this, EventArgs.Empty);

    private void OnAgainClicked(object? sender, EventArgs e) => DirectionRequested?.Invoke(this, EventArgs.Empty);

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
