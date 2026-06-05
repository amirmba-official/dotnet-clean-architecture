using System.Security.Claims;
using Origin.Application.Interfaces;

namespace Origin.Presentation.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid UserId
    {
        get
        {
            var userIdClaim = _httpContextAccessor.HttpContext?
                .User?
                .FindFirst(ClaimTypes.NameIdentifier)?
                .Value;

            return Guid.TryParse(userIdClaim, out var userId)
                ? userId
                : Guid.Empty;
        }
    }

    public List<string> Roles =>
        _httpContextAccessor.HttpContext?.User?
            .FindAll(ClaimTypes.Role)
            .Select(r => r.Value)
            .ToList() ?? new();

    public List<string> Permissions()
    {
        var permissionsClaim = _httpContextAccessor.HttpContext?.User?
            .FindFirst("Permissions");
        if (permissionsClaim == null)
            return new();

        return permissionsClaim.Value.Split(',').ToList();
    }

    public bool HasPermission(string permission)
    {
        if (string.IsNullOrWhiteSpace(permission)) return false;

        string permissionToLower = permission.ToLowerInvariant();
        return Permissions().Any(
            p => p.Equals(permissionToLower, StringComparison.OrdinalIgnoreCase));
    }
}
