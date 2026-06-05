using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Origin.Application.Common.Results;
using Origin.Application.IntegrationInterfaces;
using Origin.Application.Interfaces;
using Origin.Domain.Enums;
using Origin.Domain.Interfaces;

namespace Origin.Application.Features.Users.Commands;

public sealed class ResendVerifyCode
{
    public record ResendVerifyCodeCommand(string PhoneNumber) : IRequest<Result<ResendVerifyCodeResponse>>;

    public sealed class ResendVerifyCodeHandler(
        IUserService userService,
        ISmsService smsService,
        IUnitOfWork unitOfWork)
        : IRequestHandler<ResendVerifyCodeCommand, Result<ResendVerifyCodeResponse>>
    {
        public async Task<Result<ResendVerifyCodeResponse>> Handle(
            ResendVerifyCodeCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
                throw new ArgumentNullException(nameof(request.PhoneNumber));

            // fetch user from database with phone number
            var user = await userService.GetEntityByAsync(user =>
                user.PhoneNumber == request.PhoneNumber &&
                !user.RemovedAtTicks.HasValue);

            if (user == null)
                return Result<ResendVerifyCodeResponse>
                    .Failure(UserErrors.NotFound(request.PhoneNumber));

            // check user status
            if (user.Status == UserStatus.Ban)
                return Result<ResendVerifyCodeResponse>
                    .Failure(UserErrors.Banned);

            // generate new verification code for current user
            string verifyCode = await userService.GenerateVerifyCodeAsync(cancellationToken);
            user.SetVerificationCode(verifyCode);
            user.UpdateModifyDateTime();

            // save changes into database
            await unitOfWork.SaveChangesAsync(cancellationToken);

            // send new verification code to user phone number
            await smsService.SendVerificationCode(
                user.PhoneNumber ?? "", verifyCode);

            var response = new ResendVerifyCodeResponse()
            {
                Id = user.Id
            };

            return Result<ResendVerifyCodeResponse>.Success(response);
        }
    }

    public sealed class ResendVerifyCodeResponse
    {
        public Guid Id { get; init; }
    }
}
