using System;
using System.Collections.Generic;
using System.Text;
using Origin.Application.Generic;
using Origin.Application.Models.UserPermission;
using Origin.Domain.Models.Postgres;

namespace Origin.Application.Interfaces;

public interface IUserPermissionService : IGenericService<UserPermission>
{
    Task<IEnumerable<UserPermissionItem>> GetUserPermissionsAsync(
        Guid userId, CancellationToken ct = default);
    Task AddToPermissions(Guid userId, string[] permissionsName);
}
