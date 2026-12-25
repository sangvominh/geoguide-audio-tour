using GeoGuide.Cms.Data;
using GeoGuide.Cms.Models;
using GeoGuide.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Cms.Controllers.Api;

/// <summary>Records that a visitor listened to a place. Open to everyone, because visitors have no account.</summary>
[ApiController]
[Route(ApiRoutes.PlaybackLogs)]
public class PlaybackLogsApiController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(PlaybackLogDto request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty
            || request.TriggerType is not (TriggerTypes.Gps or TriggerTypes.Manual or TriggerTypes.Qr)
            || request.DurationSeconds is < 0 or > 86400
            || string.IsNullOrWhiteSpace(request.DeviceId)
            || request.DeviceId.Length > 200)
        {
            return BadRequest();
        }

        if (!await dbContext.Pois.AnyAsync(p => p.Id == request.PoiId, cancellationToken))
        {
            return NotFound();
        }

        // The app sends a log again when it did not receive the first answer.
        if (await dbContext.PlaybackLogs.AnyAsync(l => l.Id == request.Id, cancellationToken))
        {
            return NoContent();
        }

        dbContext.PlaybackLogs.Add(new PlaybackLog
        {
            Id = request.Id,
            PoiId = request.PoiId,
            PlayedAt = request.PlayedAt.ToUniversalTime(),
            TriggerType = request.TriggerType,
            DurationSeconds = request.DurationSeconds,
            DeviceId = request.DeviceId
        });
        await dbContext.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
