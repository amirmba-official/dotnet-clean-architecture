using System;
using System.Collections.Generic;
using System.Text;
using Origin.Domain.Interfaces;
using Origin.Domain.Models.Postgres;
using Origin.Infrastructure.Context;

namespace Origin.Infrastructure.Repository;

public sealed class UserRepository(AppPostgresDbContext context)
    : GenericRepository<User>(context), IUserRepository;
