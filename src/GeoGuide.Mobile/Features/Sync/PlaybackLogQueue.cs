using System.Net;
using System.Text.Json;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Sync;

/// <summary>Reports listens to the server. A log stays on the phone until the server has answered.</summary>
public sealed class PlaybackLogQueue(HttpClient http, LocalDatabase database)
{
    private readonly SemaphoreSlim _sending = new(1, 1);

    public async Task AddAsync(Guid poiId, string triggerType, DateTimeOffset startedAt)
    {
        var log = new PlaybackLogDto
        {
            Id = Guid.NewGuid(),
            PoiId = poiId,
            PlayedAt = startedAt,
            TriggerType = triggerType,
            DurationSeconds = (int)(DateTimeOffset.UtcNow - startedAt).TotalSeconds,
            DeviceId = AppSettings.DeviceId
        };

        await database.AddPendingLogAsync(new PendingLog
        {
            Id = log.Id.ToString(),
            Json = JsonSerializer.Serialize(log, JsonSerializerOptions.Web)
        });
    }

    public async Task SendPendingAsync()
    {
        if (!await _sending.WaitAsync(0))
        {
            return;
        }

        try
        {
            foreach (var pending in await database.GetPendingLogsAsync())
            {
                using var content = new StringContent(pending.Json, null, "application/json");
                using var response = await http.PostAsync(ApiRoutes.PlaybackLogs, content);

                // A refused log (for example, the place was deleted) will never be accepted, so drop it too.
                if (!response.IsSuccessStatusCode
                    && response.StatusCode is not (HttpStatusCode.BadRequest or HttpStatusCode.NotFound))
                {
                    return;
                }

                await database.DeletePendingLogAsync(pending);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // Offline: try again after the next narration or download.
        }
        finally
        {
            _sending.Release();
        }
    }
}
