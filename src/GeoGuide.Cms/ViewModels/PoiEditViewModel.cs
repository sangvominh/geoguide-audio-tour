using System.ComponentModel.DataAnnotations;

namespace GeoGuide.Cms.ViewModels;

public class PoiEditViewModel
{
    public Guid Id { get; set; }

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

    [Display(Name = "Đường dẫn ảnh (không bắt buộc)")]
    [Url]
    public string? ImageUrl { get; set; }
}
