using GeoGuide.Cms.Data;
using GeoGuide.Cms.Models;
using GeoGuide.Cms.Web;
using GeoGuide.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace GeoGuide.Cms.Controllers.Api;

/// <summary>Records that a visitor listened to a place. Open to everyone, because visitors have no account.</summary>
[ApiController]
[Route(ApiRoutes.PlaybackLogs)]
public class PlaybackLogsApiController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpPost]
    [EnableRateLimiting(RequestLimits.Listens)]
    public async Task<IActionResult> Create(PlaybackLogDto request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty
            || request.TriggerType is not (TriggerTypes.Gps or TriggerTypes.Manual or TriggerTypes.Qr)
            || request.DurationSeconds is < 0 or > 86400
            || string.IsNullOrWhiteSpace(request.DeviceId)
            || request.DeviceId.Length > 200
            // PostgreSQL cannot store this character.
            || request.DeviceId.Contains('\0')
            // A day of tolerance, because the phone's clock can be wrong.
            || request.PlayedAt > DateTimeOffset.UtcNow.AddDays(1))
        {
            return BadRequest();
        }

        if (!await dbContext.Pois.AnyAsync(p => p.Id == request.PoiId, cancellationToken))
        {
            return NotFound();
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

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Already saved: the app sends a log again when it did not receive the first answer.
        }

        return NoContent();
    }
}
