using System.ComponentModel.DataAnnotations;

namespace GeoGuide.Cms.ViewModels;

/// <summary>What a seller fills in about a place, for both a new place and a change.</summary>
public class SellerPoiViewModel
{
    [Display(Name = "Tên địa điểm")]
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Danh mục")]
    [Required, StringLength(200)]
    public string CategoryLabel { get; set; } = "Ẩm thực";

    [Display(Name = "Lời giới thiệu")]
    [Required, StringLength(3000)]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Vĩ độ")]
    [Range(-90, 90)]
    public double Latitude { get; set; }

    [Display(Name = "Kinh độ")]
    [Range(-180, 180)]
    public double Longitude { get; set; }

    /// <summary>Why the admin refused the place. Only shown, never submitted.</summary>
    public string? ReviewNote { get; set; }
}
