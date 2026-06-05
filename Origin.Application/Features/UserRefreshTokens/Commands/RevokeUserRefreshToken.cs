using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Origin.Application.Common.Results;
using Origin.Application.Interfaces;
using Origin.Domain.Interfaces;
using Origin.Domain.Models;

namespace Origin.Application.Features.UserRefreshTokens.Commands;

public sealed class RevokeUserRefreshToken
{
    public record RevokeUserRefreshTokenCommand(Guid Id) : IRequest<Result<RevokeUserRefreshTokenResponse>>;

    public sealed class RevokeUserRefreshTokenHandler(
        IUserRefreshTokenService userRefreshTokenService,
        IUnitOfWork unitOfWork)
        : IRequestHandler<RevokeUserRefreshTokenCommand, Result<RevokeUserRefreshTokenResponse>>
    {
        public async Task<Result<RevokeUserRefreshTokenResponse>> Handle(RevokeUserRefreshTokenCommand request, CancellationToken cancellationToken)
        {
            if (request.Id == Guid.Empty)
                throw new ArgumentNullException(nameof(request.Id));

            var userRefreshToken = await userRefreshTokenService.GetByIdAsync(request.Id);
            if (userRefreshToken == null)
                return Result<RevokeUserRefreshTokenResponse>
                    .Failure(UserRefreshTokenErrors.NotFound(request.Id));

            if (userRefreshToken.RemovedAtTicks.HasValue)
                return Result<RevokeUserRefreshTokenResponse>
                    .Failure(UserRefreshTokenErrors.NotFound(request.Id));

            // revoke the user refresh token
            userRefreshToken.Revoke();

            // save changes into database
            await unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new RevokeUserRefreshTokenResponse()
            {
                Id = userRefreshToken.Id
            };

            return Result<RevokeUserRefreshTokenResponse>.Success(response);
        }
    }

    public sealed class RevokeUserRefreshTokenResponse
    {
        public Guid Id { get; init; }
    }
}
