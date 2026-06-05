using System;
using System.Collections.Generic;
using System.Text;
using Origin.Application.Generic;
using Origin.Domain.Models.Postgres;

namespace Origin.Application.Interfaces;

public interface IUserService : IGenericService<User>
{
    Task<string> GenerateVerifyCodeAsync(CancellationToken cancellationToken = default);
    string GenerateRandomPassword(int length = 16);
}
