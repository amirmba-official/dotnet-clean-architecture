using System;

namespace Origin.Presentation.Models.v1.Auth;

public class AuthVerifyApiResponse : BaseApiResponse
{
    public string? AccessToken { get; set; }
}
