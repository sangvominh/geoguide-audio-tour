using System.ComponentModel.DataAnnotations;
using GeoGuide.Shared;

namespace GeoGuide.Cms.Models;

public class Poi
{
    public Guid Id { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public bool IsDeleted { get; set; }

    public Guid? TenantId { get; set; }

    public PoiTenant? Tenant { get; set; }

    public ICollection<PoiAudio> Audios { get; set; } = [];

    public ICollection<TourPoiMapping> TourMappings { get; set; } = [];

    public PoiApprovalStatus ApprovalStatus { get; set; } = PoiApprovalStatus.PendingApproval;

    /// <summary>Tells the seller why the place was refused.</summary>
    [StringLength(500)]
    public string? ReviewNote { get; set; }

    [Display(Name = "Tên địa điểm")]
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Mô tả")]
    [Required]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Vĩ độ")]
    [Range(-90, 90)]
    public double Latitude { get; set; }

    [Display(Name = "Kinh độ")]
    [Range(-180, 180)]
    public double Longitude { get; set; }

    [Display(Name = "Bán kính tự đọc (mét)")]
    [Range(1, 10000)]
    public int TriggerRadiusMeters { get; set; } = 80;

    [Display(Name = "Chờ trước khi đọc lại (phút)")]
    [Range(0, 1440)]
    public int CooldownMinutes { get; set; } = 15;

    [Display(Name = "Thứ tự ưu tiên (nhỏ hơn đứng trước)")]
    [Range(0, 1000)]
    public int Priority { get; set; } = 1;

    [Display(Name = "Mã danh mục")]
    [Required, StringLength(100)]
    public string CategoryKey { get; set; } = "attraction";

    [Display(Name = "Danh mục")]
    [Required, StringLength(200)]
    public string CategoryLabel { get; set; } = "Tham quan";

    [Display(Name = "Đường dẫn ảnh (không bắt buộc)")]
    [Url]
    public string? ImageUrl { get; set; }

    [Url]
    public string? MapUrl { get; set; }

    /// <summary>Where the introduction and the position come from.</summary>
    public List<SourceDto> Sources { get; set; } = [];

    public ICollection<PoiStory> Stories { get; set; } = [];

    [Display(Name = "Hiện trên app")]
    public bool IsActive { get; set; } = true;
}
