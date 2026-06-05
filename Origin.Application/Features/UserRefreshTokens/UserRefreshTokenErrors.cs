using System;
using System.Collections.Generic;
using System.Text;
using Origin.Application.Common;

namespace Origin.Application.Features.UserRefreshTokens;

public static class UserRefreshTokenErrors
{
    public static Error NotFound(Guid id) =>
        new("UserRefreshTokens.NotFound", $"User refresh token with id {id} was not found.");
    public static Error NotFound(string refreshToken) =>
        new("UserRefreshTokens.NotFound", $"User refresh token with token {refreshToken} was not found.");
}
