using System.ComponentModel.DataAnnotations;

namespace GeoGuide.Cms.Models;

public class PoiAudio
{
    public Guid Id { get; set; }

    public Guid PoiId { get; set; }

    public Poi? Poi { get; set; }

    [Display(Name = "Ngôn ngữ")]
    [Required, StringLength(10)]
    public string LanguageCode { get; set; } = "vi";

    [Display(Name = "Loại nội dung phát")]
    public PoiContentType ContentType { get; set; } = PoiContentType.TtsScript;

    [Display(Name = "Đường dẫn file ghi âm (không bắt buộc)")]
    [Url]
    public string? AudioUrl { get; set; }

    [Display(Name = "Lời thuyết minh")]
    public string? TtsContent { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public bool IsDeleted { get; set; }
}
