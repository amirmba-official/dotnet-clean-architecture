using Origin.Application.Generic;
using Origin.Application.Interfaces;
using Origin.Domain.Models.Postgres;
using System;
using System.Collections.Generic;
using System.Text;
using Origin.Domain.Interfaces;

namespace Origin.Application.Services;

public sealed class UserRefreshTokenService(IUnitOfWork unitOfWork)
    : GenericService<UserRefreshToken>(unitOfWork), IUserRefreshTokenService
{
}
