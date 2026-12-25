using System.ComponentModel.DataAnnotations;

namespace GeoGuide.Cms.ViewModels;

public class ChangePasswordViewModel
{
    [Display(Name = "Mật khẩu hiện tại")]
    [Required, StringLength(100), DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Display(Name = "Mật khẩu mới")]
    [Required, StringLength(100, MinimumLength = 10), DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;

    [Display(Name = "Nhập lại mật khẩu mới")]
    [Required, DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Hai mật khẩu không giống nhau.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
