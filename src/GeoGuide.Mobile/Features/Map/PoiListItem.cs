using System.ComponentModel;
using System.Globalization;
using GeoGuide.Mobile.Controls;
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
            Notify(nameof(IsHere));
        }
    }

    public bool IsPlaying
    {
        get => _isPlaying;
        set
        {
            _isPlaying = value;
            Notify(nameof(IsPlaying));
            Notify(nameof(Icon));
            Notify(nameof(ListenDescription));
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

    /// <summary>The visitor is close enough for the place to play by itself.</summary>
    public bool IsHere => DistanceMeters <= Poi.TriggerRadiusMeters;

    public string Name => StopNumber is { } number ? $"{number}. {Poi.Name}" : Poi.Name;

    public string Details => string.Join(" • ", new[]
    {
        IsVisited ? AppText.Visited : null,
        IsHere ? AppText.YouAreHere : DistanceMeters is { } meters ? FormatDistance(meters) : null,
        Poi.CategoryLabel
    }.Where(part => part is not null));

    public string Icon => IsPlaying ? Icons.Stop : Icons.Play;

    /// <summary>What a screen reader says for the icon.</summary>
    public string ListenDescription => $"{(IsPlaying ? AppText.Stop : AppText.Listen)}: {Name}";

    public static string FormatDistance(double meters) => meters < 1000
        ? $"{Math.Round(meters)} m"
        : string.Create(CultureInfo.InvariantCulture, $"{meters / 1000:0.0} km");

    private void Notify(string property) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
