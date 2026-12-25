using GeoGuide.Cms.Models;

namespace GeoGuide.Cms.ViewModels;

public class AdminReviewIndexViewModel
{
    public IReadOnlyList<Poi> PendingPois { get; set; } = [];
    public IReadOnlyList<Poi> RecentPois { get; set; } = [];
}
