using Microsoft.EntityFrameworkCore;
using Origin.Domain.Models.Postgres;
using System;
using System.Collections.Generic;
using System.Security;
using System.Text;

namespace Origin.Infrastructure.Context;

public static class AppPostgresDbContextFluents
{
    public static void Init(ModelBuilder builder)
    {
        InitConfigurations(builder);
        InitRelations(builder);
    }

    /// <summary>
    /// Initialize the tables configurations like indexes
    /// </summary>
    private static void InitConfigurations(ModelBuilder builder)
    {
        // User configurations
        builder.Entity<User>(entity =>
        {
            entity.HasIndex(user => user.UserName);
            entity.HasIndex(user => user.FirstName);
            entity.HasIndex(user => user.LastName);
            entity.HasIndex(user => user.PhoneNumber);
            entity.HasIndex(user => user.CreatedAt);
            entity.HasIndex(user => user.CreatedAtTicks);
        });

        // Role configurations
        builder.Entity<Role>(entity =>
        {
            entity.HasIndex(role => role.Name);
            entity.HasIndex(role => role.SystemName);
            entity.HasIndex(role => role.CreatedAt);
            entity.HasIndex(role => role.CreatedAtTicks);
        });

        // Permission configurations
        builder.Entity<Permission>(entity =>
        {
            entity.HasIndex(permission => permission.Name);
            entity.HasIndex(permission => permission.SystemName);
            entity.HasIndex(permission => permission.CreatedAt);
            entity.HasIndex(permission => permission.CreatedAtTicks);
        });

        // User Role configurations
        builder.Entity<UserRole>(entity =>
        {
            entity.HasIndex(userRole => userRole.CreatedAt);
            entity.HasIndex(userRole => userRole.CreatedAtTicks);
        });

        // User Permission configurations
        builder.Entity<UserPermission>(entity =>
        {
            entity.HasIndex(userPermission => userPermission.CreatedAt);
            entity.HasIndex(userPermission => userPermission.CreatedAtTicks);
        });

        // User Refresh Token configurations
        builder.Entity<UserRefreshToken>(entity =>
        {
            entity.HasIndex(userRefreshToken => userRefreshToken.Token);
            entity.HasIndex(userRefreshToken => userRefreshToken.ExpiresAt);
            entity.HasIndex(userRefreshToken => userRefreshToken.CreatedAt);
            entity.HasIndex(userRefreshToken => userRefreshToken.CreatedAtTicks);
        });
    }

    /// <summary>
    /// Initialize the tables relations
    /// </summary>
    private static void InitRelations(ModelBuilder builder)
    {
        // User Role Table Fluents
        builder.Entity<UserRole>()
            .HasOne(one => one.User)
            .WithMany(many => many.UserRoles)
            .HasForeignKey(fk => fk.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<UserRole>()
            .HasOne(one => one.Role)
            .WithMany(many => many.UserRoles)
            .HasForeignKey(fk => fk.RoleId)
            .OnDelete(DeleteBehavior.NoAction);

        // User Permission Table Fluents
        builder.Entity<UserPermission>()
            .HasOne(one => one.User)
            .WithMany(many => many.UserPermissions)
            .HasForeignKey(fk => fk.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<UserPermission>()
            .HasOne(one => one.Permission)
            .WithMany(many => many.UserPermissions)
            .HasForeignKey(fk => fk.PermissionId)
            .OnDelete(DeleteBehavior.NoAction);

        // User Refresh Token Table Fluents
        builder.Entity<UserRefreshToken>()
            .HasOne(one => one.User)
            .WithMany(many => many.UserRefreshTokens)
            .HasForeignKey(fk => fk.UserId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
