using System;
using System.Collections.Generic;
using System.Text;
using Origin.Domain.Interfaces;
using Origin.Domain.Models.Postgres;
using Origin.Infrastructure.Context;

namespace Origin.Infrastructure.Repository;

public sealed class RoleRepository(AppPostgresDbContext context)
    : GenericRepository<Role>(context), IRoleRepository;
