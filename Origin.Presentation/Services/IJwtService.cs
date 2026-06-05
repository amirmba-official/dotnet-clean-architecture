using System;
using System.Security.Claims;
using Origin.Domain.Models;
using static Origin.Presentation.Services.JwtService;

namespace Origin.Presentation.Services;

public interface IJwtService
{
    string GenerateAccessToken(UserJWTSignRequest sign);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    int GetExpireRefreshTokenDays();
    int GetExpireAccessTokenMinutes();
}
