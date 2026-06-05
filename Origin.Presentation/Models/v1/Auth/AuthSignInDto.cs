using System;
using System.ComponentModel.DataAnnotations;

namespace Origin.Presentation.Models.v1.Auth;

public record AuthSignInDto
{
    [Required(ErrorMessage = "شماره همراه الزامی است.")]
    public string? PhoneNumber { get; set; }
}
