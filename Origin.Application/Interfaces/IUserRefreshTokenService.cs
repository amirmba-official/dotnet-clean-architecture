using System;
using System.Collections.Generic;
using System.Text;
using Origin.Application.Generic;
using Origin.Domain.Models.Postgres;

namespace Origin.Application.Interfaces;

public interface IUserRefreshTokenService : IGenericService<UserRefreshToken>
{
}
