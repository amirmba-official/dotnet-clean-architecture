using Origin.Application.Generic;
using Origin.Application.Interfaces;
using Origin.Application.Models.UserPermission;
using Origin.Domain.Interfaces;
using Origin.Domain.Models.Postgres;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Origin.Application.Services;

public sealed class UserPermissionService(IUnitOfWork unitOfWork, IUserService userService,
    IPermissionService permissionService) : GenericService<UserPermission>(unitOfWork), IUserPermissionService
{
    public async Task<IEnumerable<UserPermissionItem>> GetUserPermissionsAsync(
        Guid userId, CancellationToken cancellationToken = default)
    {
        return await userService.Get(user => user.Id == userId)
            .AsNoTracking()
            .SelectMany(user => user.UserPermissions ?? Enumerable.Empty<UserPermission>())
            .Select(userPermission => userPermission.Permission)
            .Select(permission => new UserPermissionItem()
            {
                Id = permission!.Id,
                Name = permission.Name,
                SystemName = permission.SystemName

            }).ToListAsync(cancellationToken);
    }

    public async Task AddToPermissions(Guid userId, string[] permissionsName)
    {
        if (permissionsName.Length == 0)
            return;

        var permissions = await permissionService.GetPermissionsFromNamesAsync(permissionsName);
        foreach (var permission in permissions)
        {
            await CreateAsync(new UserPermission(Guid.NewGuid(), userId, permission.Id));
        }

        // save changes into user permission database table
        await unitOfWork.SaveChangesAsync();
    }
}
