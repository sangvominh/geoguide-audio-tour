using GeoGuide.Cms.Data;
using GeoGuide.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Cms.Controllers.Api;

/// <summary>Sends the app every published place, with its narration in all languages.</summary>
[ApiController]
[Route(ApiRoutes.Pois)]
public class PoisApiController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IReadOnlyList<PoiDto>> GetAll(CancellationToken cancellationToken)
    {
        return await dbContext.Pois
            .Where(p => p.IsActive)
            .OrderBy(p => p.Priority)
            .ThenBy(p => p.Name)
            .Select(p => new PoiDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                TriggerRadiusMeters = p.TriggerRadiusMeters,
                CooldownMinutes = p.CooldownMinutes,
                Priority = p.Priority,
                CategoryLabel = p.CategoryLabel,
                Contents = p.Audios
                    .OrderBy(a => a.LanguageCode)
                    .ThenByDescending(a => a.UpdatedAt)
                    .Select(a => new PoiContentDto
                    {
                        LanguageCode = a.LanguageCode,
                        Script = a.TtsContent,
                        AudioUrl = a.AudioUrl
                    })
                    .ToList()
            })
            .ToListAsync(cancellationToken);
    }
}
