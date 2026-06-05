using System;
using System.Collections.Generic;
using System.Text;

namespace Origin.Application.Interfaces;

public interface ICurrentUserService
{
    Guid UserId { get; }
    List<string> Roles { get; }
    List<string> Permissions();
    bool HasPermission(string permission);
}
