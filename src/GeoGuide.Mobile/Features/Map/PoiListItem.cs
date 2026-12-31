using System.ComponentModel;
using System.Globalization;
using GeoGuide.Mobile.Controls;
using GeoGuide.Mobile.Features.Photos;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Map;

/// <summary>One row in the list of places. On a tour the row has the number of the stop.</summary>
public sealed class PoiListItem(PoiDto poi, int? stopNumber = null) : INotifyPropertyChanged
{
    private double? _distanceMeters;
    private bool _isPlaying;
    private bool _isVisited;
    private IReadOnlyList<Story> _stories = StoriesOf(poi);
    private IReadOnlyList<bool> _heard = StoriesOf(poi).Select(_ => false).ToList();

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

    /// <summary>One entry for each story, in the order they are told; empty for a place that only has an introduction.</summary>
    public IReadOnlyList<bool> Heard => HasStories ? _heard : [];

    public bool HasStories => _stories[0].Title.Length > 0;

    public bool IsAllHeard => _heard.All(heard => heard);

    /// <summary>The title of the story the play button starts.</summary>
    public string StoryTitle => _stories[Math.Max(0, _heard.ToList().IndexOf(false))].Title;

    public IEnumerable<string> StoryTitles => _stories.Select(story => story.Title);

    public ImageSource? Photo { get; } = PlacePhotos.For(poi.Id)?.Now?.Source;

    public string? PhotoCredit { get; } = PlacePhotos.For(poi.Id)?.Now?.Credit;

    public bool HasPhoto => Photo is not null;

    /// <summary>Call when the visitor has heard a story or changed the language.</summary>
    public void ShowStories(IReadOnlySet<Guid> heardStories)
    {
        _stories = StoriesOf(Poi);
        _heard = _stories.Select(story => heardStories.Contains(story.Id)).ToList();
        Notify(nameof(Heard));
        Notify(nameof(HasStories));
        Notify(nameof(StoryTitle));
        Notify(nameof(Details));
    }

    private static IReadOnlyList<Story> StoriesOf(PoiDto poi) => Story.Of(poi, AppSettings.Language ?? Languages.Vietnamese);

    /// <summary>The visitor is close enough for the place to play by itself.</summary>
    public bool IsHere => DistanceMeters <= Poi.TriggerRadiusMeters;

    public string Name => StopNumber is { } number ? $"{number}. {Poi.Name}" : Poi.Name;

    public string Details => string.Join(" • ", new[]
    {
        IsVisited ? AppText.Visited : null,
        IsHere ? AppText.YouAreHere : DistanceMeters is { } meters ? FormatDistance(meters) : null,
        HasStories ? AppText.StoryCount(_stories.Count) : AppText.Category(Poi.CategoryLabel)
    }.Where(part => part is not null));

    public string Icon => IsPlaying ? Icons.Stop : Icons.Play;

    /// <summary>What a screen reader says for the icon.</summary>
    public string ListenDescription => $"{(IsPlaying ? AppText.Stop : AppText.Listen)}: {Name}";

    public static string FormatDistance(double meters) => meters < 1000
        ? $"{Math.Round(meters)} m"
        : string.Create(CultureInfo.GetCultureInfo(AppSettings.Language ?? Languages.Vietnamese), $"{meters / 1000:0.0} km");

    private void Notify(string property) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
