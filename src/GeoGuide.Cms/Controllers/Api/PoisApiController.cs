using GeoGuide.Cms.Data;
using GeoGuide.Cms.Web;
using GeoGuide.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Cms.Controllers.Api;

/// <summary>Sends the app every published place, with its narration in all languages.</summary>
[ApiController]
[Route(ApiRoutes.Pois)]
public class PoisApiController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [OutputCache(PolicyName = AppContentCache.Policy)]
    public async Task<IReadOnlyList<PoiDto>> GetAll(CancellationToken cancellationToken)
    {
        return await dbContext.Pois
            .Where(p => p.IsActive)
            .OrderBy(p => p.Priority)
            .ThenBy(p => p.Name)
            .SelectDto()
            .ToListAsync(cancellationToken);
    }
}
