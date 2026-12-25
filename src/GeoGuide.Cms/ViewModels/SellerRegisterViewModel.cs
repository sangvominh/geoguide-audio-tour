using System.ComponentModel.DataAnnotations;

namespace GeoGuide.Cms.ViewModels;

public class SellerRegisterViewModel
{
    [Display(Name = "Tên quán")]
    [Required, StringLength(200)]
    public string TenantName { get; set; } = string.Empty;

    [Display(Name = "Tên của bạn")]
    [Required, StringLength(200)]
    public string OwnerDisplayName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Mật khẩu")]
    [Required, StringLength(100, MinimumLength = 10), DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Nhập lại mật khẩu")]
    [Required, DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Hai mật khẩu không giống nhau.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
