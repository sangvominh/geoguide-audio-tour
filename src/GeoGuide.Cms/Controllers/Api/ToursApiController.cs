using GeoGuide.Cms.Data;
using GeoGuide.Cms.ViewModels;
using GeoGuide.Cms.Web;
using GeoGuide.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Cms.Controllers.Api;

/// <summary>Sends the app every published tour. Hidden places are left out, and so is a tour with too few places left.</summary>
[ApiController]
[Route(ApiRoutes.Tours)]
public class ToursApiController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [OutputCache(PolicyName = AppContentCache.Policy)]
    public async Task<IReadOnlyList<TourDto>> GetAll(CancellationToken cancellationToken)
    {
        return await dbContext.Tours
            .Where(t => t.IsActive && t.PoiMappings.Count(m => m.Poi!.IsActive) >= TourFormViewModel.MinimumStops)
            // Oldest first: the names sort differently from one database to the next.
            .OrderBy(t => t.CreatedAt)
            .ThenBy(t => t.Name)
            .Select(t => new TourDto
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description,
                PoiIds = t.PoiMappings
                    .Where(m => m.Poi!.IsActive)
                    .OrderBy(m => m.OrderIndex)
                    .Select(m => m.PoiId)
                    .ToList()
            })
            .ToListAsync(cancellationToken);
    }
}
