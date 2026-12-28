using GeoGuide.Shared;

namespace GeoGuide.Cms.Models;

/// <summary>A short true story about a place, with its own sources.</summary>
public class PoiStory
{
    /// <summary>Phones remember heard stories by this id, so keep it when the text changes.</summary>
    public Guid Id { get; set; }

    public Guid PoiId { get; set; }

    public Poi? Poi { get; set; }

    /// <summary>1 is told first.</summary>
    public int OrderIndex { get; set; }

    public List<StoryTextDto> Texts { get; set; } = [];

    public List<SourceDto> Sources { get; set; } = [];
}
