using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace GeoGuide.Cms.Web;

/// <summary>Replaces the framework's English form errors, in the browser and on the server.</summary>
public sealed class VietnameseValidationMessages : IValidationMetadataProvider
{
    public static void Configure(MvcOptions options)
    {
        options.ModelMetadataDetailsProviders.Add(new VietnameseValidationMessages());

        var messages = options.ModelBindingMessageProvider;
        messages.SetValueIsInvalidAccessor(_ => "Giá trị không hợp lệ.");
        messages.SetValueMustNotBeNullAccessor(_ => "Không được để trống.");
        messages.SetAttemptedValueIsInvalidAccessor((_, name) => $"{name} không hợp lệ.");
        messages.SetUnknownValueIsInvalidAccessor(name => $"{name} không hợp lệ.");
        messages.SetValueMustBeANumberAccessor(name => $"{name} phải là số, ví dụ 10.76.");
        messages.SetMissingBindRequiredValueAccessor(name => $"{name} không được để trống.");
    }

    public void CreateValidationMetadata(ValidationMetadataProviderContext context)
    {
        foreach (var attribute in context.ValidationMetadata.ValidatorMetadata.OfType<ValidationAttribute>())
        {
            var message = attribute switch
            {
                RequiredAttribute => "{0} không được để trống.",
                StringLengthAttribute { MinimumLength: > 0 } => "{0} phải có từ {2} đến {1} ký tự.",
                StringLengthAttribute => "{0} dài tối đa {1} ký tự.",
                RangeAttribute => "{0} phải từ {1} đến {2}.",
                EmailAddressAttribute => "Email không hợp lệ.",
                UrlAttribute => "{0} phải bắt đầu bằng http:// hoặc https://.",
                _ => null
            };

            if (message is not null)
            {
                attribute.ErrorMessage = message;
            }
        }
    }
}

/// <summary>Replaces the English errors shown when an account cannot be created.</summary>
public sealed class VietnameseIdentityErrors : IdentityErrorDescriber
{
    public override IdentityError DuplicateEmail(string email) => Error(nameof(DuplicateEmail), "Email này đã được đăng ký.");
    public override IdentityError DuplicateUserName(string userName) => Error(nameof(DuplicateUserName), "Email này đã được đăng ký.");
    public override IdentityError InvalidUserName(string? userName) => Error(nameof(InvalidUserName), "Email chỉ được gồm chữ không dấu, số và các ký tự - . _ @ +");
    public override IdentityError PasswordTooShort(int length) => Error(nameof(PasswordTooShort), $"Mật khẩu phải có ít nhất {length} ký tự.");
    public override IdentityError PasswordRequiresDigit() => Error(nameof(PasswordRequiresDigit), "Mật khẩu phải có ít nhất một chữ số.");
    public override IdentityError PasswordRequiresLower() => Error(nameof(PasswordRequiresLower), "Mật khẩu phải có ít nhất một chữ thường.");
    public override IdentityError PasswordRequiresUpper() => Error(nameof(PasswordRequiresUpper), "Mật khẩu phải có ít nhất một chữ hoa.");

    public override IdentityError PasswordMismatch() => Error(nameof(PasswordMismatch), "Mật khẩu hiện tại không đúng.");

    private static IdentityError Error(string code, string description) => new() { Code = code, Description = description };
}
