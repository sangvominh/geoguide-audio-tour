using System.ComponentModel;
using System.Globalization;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Map;

/// <summary>One row in the list of places.</summary>
public sealed class PoiListItem(PoiDto poi) : INotifyPropertyChanged
{
    private double? _distanceMeters;
    private bool _isPlaying;

    public event PropertyChangedEventHandler? PropertyChanged;

    public PoiDto Poi { get; } = poi;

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

    public string Name => Poi.Name;

    public string Details => DistanceMeters is { } meters
        ? $"{Poi.CategoryLabel} • {FormatDistance(meters)}"
        : Poi.CategoryLabel;

    /// <summary>Material icon: stop or play.</summary>
    public string Icon => IsPlaying ? "\ue047" : "\ue037";

    public static string FormatDistance(double meters) => meters < 1000
        ? $"{Math.Round(meters)} m"
        : string.Create(CultureInfo.InvariantCulture, $"{meters / 1000:0.0} km");

    private void Notify(string property) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
