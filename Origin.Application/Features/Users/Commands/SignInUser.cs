using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;
using MediatR;
using Origin.Application.Common.Results;
using Origin.Application.IntegrationInterfaces;
using Origin.Application.IntegrationServices;
using Origin.Application.Interfaces;
using Origin.Application.Utils;
using Origin.Domain.Enums;
using Origin.Domain.Interfaces;
using Origin.Domain.Models;
using Origin.Domain.Models.Postgres;

namespace Origin.Application.Features.Users.Commands;

public sealed class SignInUser
{
    public record SignInUserCommand(string PhoneNumber) : IRequest<Result<SignInUserResponse>>;

    public sealed class SignInUserHandler(
        IUserService userService,
        IUserRoleService userRoleService,
        ISmsService smsService,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
        : IRequestHandler<SignInUserCommand, Result<SignInUserResponse>>
    {
        public async Task<Result<SignInUserResponse>> Handle(SignInUserCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
                throw new ArgumentNullException(nameof(request.PhoneNumber));

            var existingUser = await userService.GetEntityByAsync(user =>
                user.PhoneNumber == request.PhoneNumber);

            if (existingUser == null)
            {
                // create a new user with passed phone number
                Guid newUserId = Guid.NewGuid();

                // generate random password hash
                string passwordHash = passwordHasher.Hash(
                    userService.GenerateRandomPassword());

                // generate verification code
                string verificationCode =
                    await userService.GenerateVerifyCodeAsync(cancellationToken);

                var newUser = new User(newUserId, null, null, request.PhoneNumber,
                    request.PhoneNumber, false, null, false, passwordHash,
                    verificationCode,null, UserStatus.WaitVerify);

                // insert the new user into database
                await userService.CreateAsync(newUser);

                // add user to specified role name
                await userRoleService.AddToRoles(newUserId, ["user"]);

                // save changes into database
                await unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new SignInUserResponse()
                {
                    UserId = newUserId
                };

                return Result<SignInUserResponse>.Success(response);
            }

            // authorize user and sign user credential
            if (existingUser.RemovedAtTicks.HasValue)
                return Result<SignInUserResponse>
                    .Failure(UserErrors.NotFound(request.PhoneNumber));

            if (existingUser.Status != UserStatus.Ban)
            {
                // generate verification code
                string verificationCode =
                    await userService.GenerateVerifyCodeAsync(cancellationToken);

                // update user verification code
                existingUser.SetVerificationCode(verificationCode);

                // save changes into database
                await unitOfWork.SaveChangesAsync(cancellationToken);

                // send verification sms to user phone number
                await smsService.SendVerificationCode(
                    existingUser.PhoneNumber ?? "", verificationCode);

                var response = new SignInUserResponse()
                {
                    UserId = existingUser.Id
                };

                return Result<SignInUserResponse>.Success(response);
            }
            else
                return Result<SignInUserResponse>
                    .Failure(UserErrors.Banned);
        }
    }

    public sealed class SignInUserResponse
    {
        public Guid UserId { get; init; }
    }
}
