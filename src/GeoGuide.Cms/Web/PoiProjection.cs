using GeoGuide.Cms.Models;
using GeoGuide.Shared;

namespace GeoGuide.Cms.Web;

public static class PoiProjection
{
    /// <summary>Loads places in the form that visitors receive, in the app and on the web page of a QR code.</summary>
    public static IQueryable<PoiDto> SelectDto(this IQueryable<Poi> pois) =>
        pois.Select(p => new PoiDto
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
        });
}
