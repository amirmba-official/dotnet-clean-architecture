using System;

namespace Origin.Presentation.Models.v1.Auth;

public class AuthRefreshApiResponse : BaseApiResponse
{
    public string? AccessToken { get; set; }
}
