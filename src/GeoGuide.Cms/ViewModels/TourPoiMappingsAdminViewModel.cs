using Microsoft.AspNetCore.Mvc.Rendering;
using GeoGuide.Cms.Models;

namespace GeoGuide.Cms.ViewModels;

public class TourPoiMappingsAdminViewModel
{
    public Tour Tour { get; init; } = null!;

    public IReadOnlyList<TourPoiMapping> Mappings { get; init; } = [];

    public IReadOnlyList<SelectListItem> AvailablePois { get; init; } = [];
}
