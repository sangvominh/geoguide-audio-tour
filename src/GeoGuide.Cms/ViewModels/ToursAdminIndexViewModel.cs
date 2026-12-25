using GeoGuide.Cms.Models;

namespace GeoGuide.Cms.ViewModels;

public class ToursAdminIndexViewModel
{
    public IReadOnlyList<Tour> Tours { get; init; } = [];
}
