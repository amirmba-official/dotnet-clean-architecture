using System;
using System.Collections.Generic;
using System.Text;
using Origin.Domain.Interfaces;
using Origin.Domain.Models.Postgres;
using Origin.Infrastructure.Repository;

namespace Origin.Infrastructure.Context;

public sealed class UserPermissionRepository(AppPostgresDbContext context)
    : GenericRepository<UserPermission>(context), IUserPermissionRepository;
