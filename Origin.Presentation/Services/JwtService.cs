using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Origin.Application.Interfaces;

namespace Origin.Presentation.Services;

public class JwtService(
    IConfiguration configuration,
    IUserRoleService userRoleService,
    IUserPermissionService userPermissionService) : IJwtService
{
    private readonly IUserRoleService _userRoleService = userRoleService;
    private readonly IUserPermissionService _userPermissionService = userPermissionService;

    public string GenerateAccessToken(UserJWTSignRequest sign)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, sign.UserId.ToString()),
            new Claim(ClaimTypes.Name, sign.UserName ?? ""),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("UserFullName", $"{sign.FirstName} {sign.LastName}"),
            new Claim(ClaimTypes.Email, sign.Email ?? ""),
        };

        // fetch user roles and add to claims
        claims.AddRange(sign.UserRoles.Select(role =>
            new Claim(ClaimTypes.Role, role)));

        // fetch user permissions and add to claims
        claims.Add(new Claim("Permissions", string.Join(',',
            sign.UserPermissions)));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"] ?? ""));

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                int.Parse(configuration["Jwt:AccessTokenMinutes"] ?? "15")),
            signingCredentials: new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }

    public int GetExpireAccessTokenMinutes() =>
        int.Parse(configuration["Jwt:AccessTokenMinutes"] ?? "15");

    public int GetExpireRefreshTokenDays() =>
        int.Parse(configuration["Jwt:RefreshTokenDays"] ?? "30");

    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        var parameters = new TokenValidationParameters
        {
            ValidateAudience = true,
            ValidateIssuer = true,
            ValidateLifetime = false,
            ValidateIssuerSigningKey = true,
            ValidIssuer = configuration["Jwt:Issuer"],
            ValidAudience = configuration["Jwt:Audience"],
            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"] ?? ""))
        };

        return new JwtSecurityTokenHandler()
            .ValidateToken(token, parameters, out _);
    }

    public record UserJWTSignRequest(
        Guid UserId, string? UserName,
        string? FirstName, string? LastName,
        string? Email, IEnumerable<string> UserRoles, IEnumerable<string> UserPermissions);
}
