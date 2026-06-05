using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Origin.Application.Common.Results;
using Origin.Application.Interfaces;
using Origin.Domain.Interfaces;
using Origin.Domain.Models;
using Origin.Domain.Models.Postgres;

namespace Origin.Application.Features.UserRefreshTokens.Commands;

public sealed class CreateUserRefreshToken
{
    public sealed class CreateUserRefreshTokenCommand : IRequest<Result<CreateUserRefreshTokenResponse>>
    {
        public Guid UserId { get; set; }
        public required string Token { get; set; }
        public DateTimeOffset ExpireAt { get; set; }
    }

    public sealed class CreateUserRefreshTokenHandler(
        IUserRefreshTokenService userRefreshTokenService,
        IUnitOfWork unitOfWork)
        : IRequestHandler<CreateUserRefreshTokenCommand, Result<CreateUserRefreshTokenResponse>>
    {
        public async Task<Result<CreateUserRefreshTokenResponse>> Handle(CreateUserRefreshTokenCommand request, CancellationToken cancellationToken)
        {
            if (request.UserId == Guid.Empty)
                throw new ArgumentNullException(nameof(request.UserId));
            if (string.IsNullOrWhiteSpace(request.Token))
                throw new ArgumentNullException(nameof(request.Token));

            // create new user refresh token
            Guid newUserRefreshTokenId = Guid.NewGuid();

            var newUserRefreshToken = new UserRefreshToken(
                newUserRefreshTokenId, request.UserId, request.Token, request.ExpireAt);

            // insert new user refresh token into database
            await userRefreshTokenService.CreateAsync(newUserRefreshToken);

            // save changes to database
            await unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new CreateUserRefreshTokenResponse()
            {
                Id = newUserRefreshTokenId
            };

            return Result<CreateUserRefreshTokenResponse>.Success(response);
        }
    }

    public sealed class CreateUserRefreshTokenResponse
    {
        public Guid Id { get; set; }
    }
}
