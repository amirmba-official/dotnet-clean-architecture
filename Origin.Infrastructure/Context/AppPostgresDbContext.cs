using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Origin.Domain.Models.Postgres;

namespace Origin.Infrastructure.Context;

public sealed class AppPostgresDbContext(
    DbContextOptions<AppPostgresDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; private set; }
    public DbSet<Role> Roles { get; private set; }
    public DbSet<Permission> Permissions { get; private set; }
    public DbSet<UserRole> UserRoles { get; private set; }
    public DbSet<UserPermission> UserPermissions { get; private set; }
    public DbSet<UserRefreshToken> UserRefreshTokens { get; private set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        AppPostgresDbContextFluents.Init(modelBuilder);
    }
}
