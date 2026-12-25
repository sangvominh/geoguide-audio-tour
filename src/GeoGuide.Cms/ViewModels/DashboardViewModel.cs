using GeoGuide.Cms.Models;

namespace GeoGuide.Cms.ViewModels;

public class DashboardViewModel
{
    public int PublishedPois { get; init; }
    public int PendingPois { get; init; }
    public int ListensThisWeek { get; init; }
    public IReadOnlyList<Poi> PoisWithoutContent { get; init; } = [];
}
