using System;
using System.Collections.Generic;
using System.Text;
using Origin.Application.Generic;
using Origin.Domain.Models.Postgres;

namespace Origin.Application.Interfaces;

public interface IPermissionService : IGenericService<Permission>
{
    Task<IEnumerable<Permission>> GetPermissionsFromIdsAsync(string[] ids);
    Task<IEnumerable<Permission>> GetPermissionsFromNamesAsync(string[] names);
}
