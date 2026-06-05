using System.Security.Claims;

namespace Origin.Presentation.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static bool HasPermission(this ClaimsPrincipal user, string permission)
    {
        if (user == null || string.IsNullOrEmpty(permission))
            return false;

        // Get the Permissions claim
        var permissionsClaim = user.FindFirstValue("Permissions");

        if (string.IsNullOrEmpty(permissionsClaim))
            return false;

        // Split comma-separated permissions
        var permissions = permissionsClaim.Split(',', StringSplitOptions.RemoveEmptyEntries);

        // Check if the permission exists (case-insensitive)
        return permissions.Any(p => p.Equals(permission, StringComparison.OrdinalIgnoreCase));
    }

    public static bool HasAnyPermission(this ClaimsPrincipal user, params string[] permissions)
    {
        return permissions.Any(p => user.HasPermission(p));
    }

    public static bool HasRole(this ClaimsPrincipal user, string role)
    {
        if (user == null || string.IsNullOrEmpty(role))
            return false;

        return user.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Any(c => c.Value.Equals(role, StringComparison.OrdinalIgnoreCase));
    }

    public static bool HasAnyRole(this ClaimsPrincipal user, params string[] roles)
    {
        return roles.Any(r => user.HasRole(r));
    }
}
