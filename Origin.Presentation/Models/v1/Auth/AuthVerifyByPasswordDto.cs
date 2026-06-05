using System.ComponentModel.DataAnnotations;

namespace Origin.Presentation.Models.v1.Auth;

public record AuthVerifyByPasswordDto()
{
    [Required(ErrorMessage = "نام کاربری الزامی است.")]
    public string? UserName { get; set; }

    [Required(ErrorMessage = "رمز عبور الزامی است.")]
    [MinLength(8, ErrorMessage = "رمز عبور نادرست می باشد.")]
    public string? Password { get; set; }
}
