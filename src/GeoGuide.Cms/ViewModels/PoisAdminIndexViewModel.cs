using GeoGuide.Cms.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GeoGuide.Cms.ViewModels;

public class PoisAdminIndexViewModel
{
    public IReadOnlyList<Poi> Pois { get; init; } = [];
    public required SelectList TenantOptions { get; init; }
}
