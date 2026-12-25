using System.ComponentModel;
using System.Globalization;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Map;

/// <summary>One row in the list of places. On a tour the row has the number of the stop.</summary>
public sealed class PoiListItem(PoiDto poi, int? stopNumber = null) : INotifyPropertyChanged
{
    private double? _distanceMeters;
    private bool _isPlaying;
    private bool _isVisited;

    public event PropertyChangedEventHandler? PropertyChanged;

    public PoiDto Poi { get; } = poi;

    public int? StopNumber { get; } = stopNumber;

    public double? DistanceMeters
    {
        get => _distanceMeters;
        set
        {
            _distanceMeters = value;
            Notify(nameof(Details));
        }
    }

    public bool IsPlaying
    {
        get => _isPlaying;
        set
        {
            _isPlaying = value;
            Notify(nameof(Icon));
        }
    }

    /// <summary>The visitor has heard or skipped this stop of the tour.</summary>
    public bool IsVisited
    {
        get => _isVisited;
        set
        {
            _isVisited = value;
            Notify(nameof(Details));
        }
    }

    public string Name => StopNumber is { } number ? $"{number}. {Poi.Name}" : Poi.Name;

    public string Details => string.Join(" • ", new[]
    {
        IsVisited ? AppText.Visited : null,
        Poi.CategoryLabel,
        DistanceMeters is { } meters ? FormatDistance(meters) : null
    }.Where(part => part is not null));

    /// <summary>Material icon: stop or play.</summary>
    public string Icon => IsPlaying ? "\ue047" : "\ue037";

    public static string FormatDistance(double meters) => meters < 1000
        ? $"{Math.Round(meters)} m"
        : string.Create(CultureInfo.InvariantCulture, $"{meters / 1000:0.0} km");

    private void Notify(string property) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
