using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Origin.Application.Common.Results;
using Origin.Application.Interfaces;
using Origin.Application.Services;
using Origin.Domain.Enums;
using Origin.Domain.Interfaces;
using Origin.Domain.Models;
using Origin.Domain.Models.Postgres;

namespace Origin.Application.Features.Users.Commands;

public sealed class CreateUser
{
    public sealed class CreateUserCommand : IRequest<Result<CreateUserResponse>>
    {
        public string UserName { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public List<string> RolesName { get; set; } = new();
        public List<string> PermissionsSystemName { get; set; } = new();
    }

    public sealed class CreateUserCommandHandler(
        IUserService userService,
        IUserRoleService userRoleService,
        IUserPermissionService userPermissionService,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork) : IRequestHandler<CreateUserCommand, Result<CreateUserResponse>>
    {
        public async Task<Result<CreateUserResponse>> Handle(
            CreateUserCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.UserName))
                throw new ArgumentNullException(nameof(request.UserName));
            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
                throw new ArgumentNullException(nameof(request.PhoneNumber));

            // validate phone number
            if (request.PhoneNumber != null &&
                !request.PhoneNumber.StartsWith("09"))
                return Result<CreateUserResponse>
                    .Failure(UserErrors.InvalidPhoneNumber);

            /* validate username and check in database to
            ensure unique username, phone number and email address is entered */
            var existingUser = await userService.GetEntityByAsync(user =>
                (user.UserName == request.UserName) ||
                (user.PhoneNumber != null &&
                    user.PhoneNumber == request.PhoneNumber) ||
                (user.Email != null &&
                    user.Email == request.Email)
                );
            if (existingUser != null)
            {
                if (existingUser.UserName.Equals(request.UserName,
                        StringComparison.OrdinalIgnoreCase))
                    return Result<CreateUserResponse>
                        .Failure(UserErrors.DuplicatedUserName);
                else if (existingUser.PhoneNumber != null &&
                    existingUser.PhoneNumber.Equals(request.PhoneNumber,
                        StringComparison.OrdinalIgnoreCase))
                    return Result<CreateUserResponse>
                        .Failure(UserErrors.DuplicatedPhoneNumber);
                else if (existingUser.Email != null &&
                    existingUser.Email.Equals(request.Email,
                        StringComparison.OrdinalIgnoreCase))
                    return Result<CreateUserResponse>
                        .Failure(UserErrors.DuplicatedEmail);
            }

            // generate verify code for new user
            string verifyCode = await userService.GenerateVerifyCodeAsync(cancellationToken);

            // generate random password hash
            string randomPassword = userService.GenerateRandomPassword();
            string passwordHash = passwordHasher.Hash(randomPassword);

            Guid userId = Guid.NewGuid();
            User newUser = new User(userId, request.FirstName, request.LastName,
                request.UserName, request.PhoneNumber,
                false, request.Email, false, passwordHash,
                verifyCode, null, UserStatus.WaitVerify);

            // add new user to database
            await userService.CreateAsync(newUser);

            // add user to roles
            if (request.RolesName.Any())
                await userRoleService.AddToRoles(userId,
                    request.RolesName.ToArray());

            // add user to permissions
            if (request.PermissionsSystemName.Any())
                await userPermissionService.AddToPermissions(userId,
                    request.PermissionsSystemName.ToArray());

            // save changes to database
            await unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new CreateUserResponse()
            {
                Id = userId
            };

            return Result<CreateUserResponse>.Success(response);
        }
    }

    public sealed class CreateUserResponse
    {
        public Guid Id { get; init; }
    }
}
