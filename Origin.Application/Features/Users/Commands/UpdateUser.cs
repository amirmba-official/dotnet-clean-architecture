using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Origin.Application.Common.Results;
using Origin.Application.Interfaces;
using Origin.Domain.Interfaces;
using Origin.Domain.Models;

namespace Origin.Application.Features.Users.Commands;

public sealed class UpdateUser
{
    public sealed class UpdateUserCommand : IRequest<Result<UpdateUserResponse>>
    {
        public required Guid Id { get; set; }
        public string? UserName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public List<string> RolesName { get; set; } = new();
        public List<string> PermissionsSystemName { get; set; } = new();
    }

    public sealed class UpdateUserHandler(
        IUserService userService,
        IUserRoleService userRoleService,
        IUserPermissionService userPermissionService,
        IUnitOfWork unitOfWork) : IRequestHandler<UpdateUserCommand, Result<UpdateUserResponse>>
    {
        public async Task<Result<UpdateUserResponse>> Handle(
            UpdateUserCommand request, CancellationToken cancellationToken)
        {
            if (request.Id == Guid.Empty)
                throw new ArgumentNullException(nameof(request.Id));
            if (string.IsNullOrWhiteSpace(request.UserName))
                throw new ArgumentNullException(nameof(request.UserName));
            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
                throw new ArgumentNullException(nameof(request.PhoneNumber));

            // validate phone number
            if (request.PhoneNumber != null &&
                !request.PhoneNumber.StartsWith("09"))
                return Result<UpdateUserResponse>
                    .Failure(UserErrors.InvalidPhoneNumber);

            // get current user
            var currentUser = await userService.Get(user =>
                user.Id == request.Id &&
                !user.RemovedAtTicks.HasValue)
                .Include(user => user.UserRoles)
                .Include(user => user.UserPermissions)
                .FirstOrDefaultAsync(cancellationToken);

            if (currentUser == null)
                return Result<UpdateUserResponse>
                    .Failure(UserErrors.NotFound(request.Id));

            // check new username, phone number and email to has unique values
            var existingUser = await userService.GetEntityByAsync(user =>
                user.Id != currentUser.Id &&
                ((user.UserName == request.UserName) ||
                (user.PhoneNumber != null &&
                    user.PhoneNumber == request.PhoneNumber) ||
                (user.Email != null &&
                    user.Email == request.Email))
                );

            if (existingUser != null)
            {
                if (existingUser.UserName.Equals(request.UserName,
                        StringComparison.OrdinalIgnoreCase))
                    return Result<UpdateUserResponse>
                        .Failure(UserErrors.DuplicatedUserName);
                else if (existingUser.PhoneNumber != null &&
                    existingUser.PhoneNumber.Equals(request.PhoneNumber,
                        StringComparison.OrdinalIgnoreCase))
                    return Result<UpdateUserResponse>
                        .Failure(UserErrors.DuplicatedPhoneNumber);
                else if (existingUser.Email != null &&
                    existingUser.Email.Equals(request.Email,
                        StringComparison.OrdinalIgnoreCase))
                    return Result<UpdateUserResponse>
                        .Failure(UserErrors.DuplicatedEmail);
            }

            // update current user values
            currentUser.Update(request.FirstName, request.LastName, request.UserName,
                request.PhoneNumber, request.Email);

            // set modify date time for current user
            currentUser.UpdateModifyDateTime();

            // remove all current user roles
            if (!request.RolesName.Any())
            {
                if (currentUser.UserRoles != null)
                    foreach (var userRole in currentUser.UserRoles)
                        await userRoleService.RemoveAsync(userRole);
            }

            // remove all user permissions
            if (!request.PermissionsSystemName.Any())
            {
                if (currentUser.UserPermissions != null)
                    foreach (var userPermission in currentUser.UserPermissions)
                        await userPermissionService.RemoveAsync(userPermission);
            }

            // add user to roles
            if (request.RolesName.Any())
                await userRoleService.AddToRoles(currentUser.Id,
                    request.RolesName.ToArray());

            // add user to permissions
            if (request.PermissionsSystemName.Any())
                await userPermissionService.AddToPermissions(currentUser.Id,
                    request.PermissionsSystemName.ToArray());

            // save changes to database
            await unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new UpdateUserResponse()
            {
                Id = currentUser.Id
            };

            return Result<UpdateUserResponse>.Success(response);
        }
    }

    public sealed class UpdateUserResponse
    {
        public Guid Id { get; init; }
    }
}
