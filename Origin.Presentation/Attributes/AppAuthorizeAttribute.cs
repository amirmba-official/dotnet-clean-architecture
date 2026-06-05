using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Origin.Presentation.Attributes;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
public class AppAuthorizeAttribute : AuthorizeAttribute
{
    private readonly string[] _roles;
    private readonly string[] _permissions;
    public AppAuthorizeAttribute(
        string[]? roles = null,
        string[]? permissions = null)
    {
        _roles = roles ?? Array.Empty<string>();
        _permissions = permissions ?? Array.Empty<string>();
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        // not authenticated
        if (user?.Identity?.IsAuthenticated != true)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        // role check (if provided)
        if (_roles.Length > 0 && !_roles.Any(user.IsInRole))
        {
            context.Result = new ForbidResult();
            return;
        }

        // permission check from claim
        if (_permissions.Length > 0)
        {
            var userPermissions = user
                .FindAll("Permissions")
                .Select(c => c.Value)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (!userPermissions.Any())
            {
                context.Result = new ForbidResult();
                return;
            }

            // require ALL permissions
            if (!_permissions.All(userPermissions.Contains))
            {
                context.Result = new ForbidResult();
                return;
            }
        }
    }
}
