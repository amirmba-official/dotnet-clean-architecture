using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Origin.Application.Common.Results;
using Origin.Application.Interfaces;
using Origin.Domain.Enums;
using Origin.Domain.Interfaces;
using Origin.Domain.Models;

namespace Origin.Application.Features.Users.Commands;

public sealed class VerifyUser
{
    public record VerifyUserCommand(string VerifyCode) : IRequest<Result<VerifyUserResponse>>;

    public sealed class VerifyUserHandler(
        IUserService userService,
        IUnitOfWork unitOfWork) : IRequestHandler<VerifyUserCommand, Result<VerifyUserResponse>>
    {
        public async Task<Result<VerifyUserResponse>> Handle(VerifyUserCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.VerifyCode))
                throw new ArgumentNullException(nameof(request.VerifyCode));

            var existingUser = await userService.GetEntityByAsync(
                user => user.VerificationCode == request.VerifyCode);
            if (existingUser == null ||
                existingUser.RemovedAtTicks.HasValue)
                return Result<VerifyUserResponse>
                    .Failure(UserErrors.NotFound(""));

            if (existingUser.Status == UserStatus.Ban)
                return Result<VerifyUserResponse>
                    .Failure(UserErrors.Banned);

            // set active status for existing user
            existingUser.ChangeStatus(UserStatus.Active);

            // clear existing user verify code
            existingUser.ClearVerifyCode();

            // update modify date time for existing user after applied operation
            existingUser.UpdateModifyDateTime();

            // save changes into database for existing user verification
            await unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new VerifyUserResponse()
            {
                UserId = existingUser.Id
            };

            return Result<VerifyUserResponse>.Success(response);
        }
    }

    public sealed class VerifyUserResponse
    {
        public Guid UserId { get; init; }
    }
}
