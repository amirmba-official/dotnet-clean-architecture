using System;
using System.Collections.Generic;
using System.Text;
using Origin.Application.Common;

namespace Origin.Application.Features.UserPermissions;

public static class UserPermissionErrors
{
    public static Error NotFound =
        new("UserPermissions.NotFound", "User permission was not found.");
}
