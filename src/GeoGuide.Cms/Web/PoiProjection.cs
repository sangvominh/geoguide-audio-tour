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
                .ToList(),
            Stories = p.Stories
                .OrderBy(s => s.OrderIndex)
                .Select(s => new StoryDto { Id = s.Id, Texts = s.Texts, Sources = s.Sources })
                .ToList(),
            Sources = SourcesOf(p.TenantId, p.Sources)
        });

    private static readonly SourceDto[] FromTheSeller = [new() { Name = "Chủ quán", Title = "Thông tin do chủ quán cung cấp" }];

    /// <summary>A place that a seller added without a source is labelled as the seller's own words.</summary>
    private static IReadOnlyList<SourceDto> SourcesOf(Guid? tenantId, List<SourceDto> sources) =>
        sources.Count == 0 && tenantId is not null ? FromTheSeller : sources;
}
