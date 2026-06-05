using System;
using System.Collections.Generic;
using System.Text;
using Origin.Application.Common;

namespace Origin.Application.Features.UserRoles;

public static class UserRoleErrors
{
    public static Error NotFound =
        new("UserRoles.NotFound", "Not found user roles.");
}
