using GeoGuide.Cms.Models;

namespace GeoGuide.Cms.ViewModels;

public class PoiContentsAdminIndexViewModel
{
    public Poi Poi { get; init; } = null!;

    public IReadOnlyList<PoiAudio> Contents { get; init; } = [];

    public IReadOnlyList<PoiStory> Stories { get; init; } = [];
}
