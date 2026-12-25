using System.ComponentModel.DataAnnotations;

namespace GeoGuide.Cms.ViewModels;

public class SellerRegisterViewModel
{
    [Required]
    [StringLength(200)]
    public string TenantName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Chỉ dùng chữ thường không dấu, số và dấu gạch ngang.")]
    public string TenantSlug { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 10)]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Nhập lại mật khẩu")]
    [Compare("Password", ErrorMessage = "Hai mật khẩu không giống nhau.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    public string OwnerDisplayName { get; set; } = string.Empty;
}
