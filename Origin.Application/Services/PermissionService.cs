using Microsoft.EntityFrameworkCore;
using Origin.Application.Generic;
using Origin.Application.Interfaces;
using Origin.Domain.Interfaces;
using Origin.Domain.Models.Postgres;
using System;
using System.Collections.Generic;
using System.Text;

namespace Origin.Application.Services;

public sealed class PermissionService(IUnitOfWork unitOfWork)
    : GenericService<Permission>(unitOfWork), IPermissionService
{
    public async Task<IEnumerable<Permission>> GetPermissionsFromIdsAsync(string[] ids)
    {
        var permissions = Get(permission =>
            ids.AsEnumerable().Contains(permission.Id.ToString()));

        return await permissions
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Permission>> GetPermissionsFromNamesAsync(string[] names)
    {
        var permissions = Get(permission =>
            names.AsEnumerable().Contains(permission.Name));

        return await permissions
            .AsNoTracking()
            .ToListAsync();
    }
}
