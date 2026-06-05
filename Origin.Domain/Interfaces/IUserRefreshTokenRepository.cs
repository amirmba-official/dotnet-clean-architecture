using System;
using System.Collections.Generic;
using System.Text;
using Origin.Domain.Models.Postgres;

namespace Origin.Domain.Interfaces;

public interface IUserRefreshTokenRepository : IGenericRepository<UserRefreshToken>
{
}
