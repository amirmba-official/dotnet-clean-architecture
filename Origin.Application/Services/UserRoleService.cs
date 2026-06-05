using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Origin.Application.Generic;
using Origin.Application.Interfaces;
using Origin.Domain.Interfaces;
using Origin.Domain.Models.Postgres;

namespace Origin.Application.Services;

public sealed class UserRoleService(IUnitOfWork unitOfWork, IUserService userService, IRoleService roleService)
    : GenericService<UserRole>(unitOfWork), IUserRoleService
{
    public async Task AddToRoles(Guid userId, string[] rolesName)
    {
        try
        {
            if (rolesName.Length == 0)
                return;

            var user = await userService.GetEntityByAsync(
                user => user.Id == userId);
            if (user == null) return;

            var userRoles = await Get(userRole =>
                    userRole.UserId == userId &&
                    rolesName.AsEnumerable().Contains(userRole.Role.Name))
                .Include(userRole => userRole.Role)
                .AsNoTracking()
                .ToListAsync();

            var rolesId = await roleService.Get(role =>
                    rolesName.AsEnumerable().Contains(role.Name))
                .AsNoTracking()
                .Select(role => role.Id)
                .ToListAsync();

            foreach (Guid roleId in rolesId)
            {
                bool hasRole = userRoles.Any(userRole => userRole.RoleId == roleId);

                if (!hasRole)
                    await CreateAsync(new UserRole(Guid.NewGuid(), userId, roleId));
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<IEnumerable<string>> GetUserRolesAsync(
        Guid userId, CancellationToken cancellationToken = default)
    {
        var userRoles = await Get(userRole =>
                userRole.UserId == userId &&
                !userRole.RemovedAtTicks.HasValue)
            .Include(userRole => userRole.Role)
            .Select(userRole => userRole.Role.Name ?? "")
            .ToListAsync(cancellationToken: cancellationToken);

        if (!userRoles.Any())
            return Enumerable.Empty<string>();

        return userRoles;
    }
}
