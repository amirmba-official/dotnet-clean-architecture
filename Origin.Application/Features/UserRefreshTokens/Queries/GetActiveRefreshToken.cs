using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Origin.Application.Common.Results;
using Origin.Application.Interfaces;
using Origin.Domain.Models;

namespace Origin.Application.Features.UserRefreshTokens.Queries;

public sealed class GetActiveRefreshToken
{
    public record GetActiveRefreshTokenQuery(string RefreshToken) : IRequest<Result<GetActiveRefreshTokenResponse>>;

    public sealed class GetActiveRefreshTokenHandler(IUserRefreshTokenService userRefreshTokenService)
        : IRequestHandler<GetActiveRefreshTokenQuery, Result<GetActiveRefreshTokenResponse>>
    {
        public async Task<Result<GetActiveRefreshTokenResponse>> Handle(GetActiveRefreshTokenQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                throw new ArgumentNullException(nameof(request.RefreshToken));

            var userRefreshToken = await userRefreshTokenService.GetEntityByAsync(token =>
                token.Token != null &&
                token.Token == request.RefreshToken &&
                token.ExpiresAt > DateTimeOffset.UtcNow &&
                !token.IsRevoked &&
                !token.RemovedAtTicks.HasValue
            );

            if (userRefreshToken == null)
                return Result<GetActiveRefreshTokenResponse>
                    .Failure(UserRefreshTokenErrors.NotFound(request.RefreshToken));

            var response = new GetActiveRefreshTokenResponse()
            {
                Id = userRefreshToken.Id,
                UserId = userRefreshToken.UserId
            };

            return Result<GetActiveRefreshTokenResponse>.Success(response);
        }
    }

    public sealed class GetActiveRefreshTokenResponse
    {
        public Guid Id { get; init; }
        public Guid UserId { get; init; }
    }
}
