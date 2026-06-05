using System;
using System.Collections.Generic;
using System.Text;
using Origin.Application.Generic;
using Origin.Application.Interfaces;
using Origin.Domain.Interfaces;
using Origin.Domain.Models.Postgres;

namespace Origin.Application.Services;

public sealed class RoleService(IUnitOfWork unitOfWork)
    : GenericService<Role>(unitOfWork), IRoleService
{
}
