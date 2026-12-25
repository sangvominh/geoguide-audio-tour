using System.ComponentModel;
using System.Globalization;
using GeoGuide.Mobile.Controls;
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

    public string Name => Poi.Name;

    /// <summary>The visitor is close enough for the place to play by itself.</summary>
    public bool IsHere => DistanceMeters <= Poi.TriggerRadiusMeters;

    public string Details => DistanceMeters is { } meters
        ? $"{(IsHere ? AppText.YouAreHere : FormatDistance(meters))} • {Poi.CategoryLabel}"
        : Poi.CategoryLabel;

    public string Icon => IsPlaying ? Icons.Stop : Icons.Play;

    /// <summary>What a screen reader says for the icon.</summary>
    public string ListenDescription => $"{(IsPlaying ? AppText.Stop : AppText.Listen)}: {Name}";

    public static string FormatDistance(double meters) => meters < 1000
        ? $"{Math.Round(meters)} m"
        : string.Create(CultureInfo.InvariantCulture, $"{meters / 1000:0.0} km");

    private void Notify(string property) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
