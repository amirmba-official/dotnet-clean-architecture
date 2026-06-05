using System;
using System.Collections.Generic;
using System.Text;
using Origin.Application.Generic;
using Origin.Domain.Models.Postgres;

namespace Origin.Application.Interfaces;

public interface IUserRoleService : IGenericService<UserRole>
{
    Task<IEnumerable<string>> GetUserRolesAsync(
        Guid userId, CancellationToken cancellationToken = default);
    Task AddToRoles(Guid userId, string[] rolesName);
}
