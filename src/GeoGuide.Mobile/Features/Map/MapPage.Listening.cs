using GeoGuide.Mobile.Features.Location;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Map;

/// <summary>Tells a tour stop after stop to someone who is not there, for example at home.</summary>
public partial class MapPage
{
    private bool _isListeningToTour;

    /// <summary>Whether the visitor is too far from the next stop to walk there, or the phone cannot tell.</summary>
    private bool CanListenFromHere
    {
        get
        {
            if (_isListeningToTour || _player.Current is not null || _tours.Walk?.Next is not { } next)
            {
                return false;
            }

            return _position is null
                ? _tracker.State is TrackingState.NeedsPermission or TrackingState.NeedsGps
                : GeoDistance.Meters(_position.Latitude, _position.Longitude, next.Latitude, next.Longitude) > FarMeters;
        }
    }

    /// <summary>One story per stop. It ends when the visitor stops it, plays something else or ends the tour.</summary>
    private async Task ListenToTourAsync()
    {
        if (_isListeningToTour || _tours.Walk?.Tour.Id is not { } tourId)
        {
            return;
        }

        _isListeningToTour = true;
        try
        {
            while (_tours.Walk is { Next: { } stop } walk && walk.Tour.Id == tourId)
            {
                _map.MoveTo(stop.Latitude, stop.Longitude);
                if (!await _player.PlayAsync(stop, TriggerTypes.Manual, onlyOne: true))
                {
                    break;
                }
            }
        }
        finally
        {
            _isListeningToTour = false;
            RefreshPlaces();
        }
    }
}
