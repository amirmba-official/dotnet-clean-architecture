using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Origin.Application.Common.Results;
using Origin.Application.Extensions;
using Origin.Application.Interfaces;
using Origin.Domain.Interfaces;
using Origin.Domain.Models;
using Origin.Domain.Models.Postgres;

namespace Origin.Application.Features.Users.Queries;

public sealed class GetUserById
{
    public record GetUserByIdQuery(Guid UserId) : IRequest<Result<GetUserByIdResponse>>;

    public sealed class GetUserByIdHandler(IUserService userService)
        : IRequestHandler<GetUserByIdQuery, Result<GetUserByIdResponse>>
    {
        public async Task<Result<GetUserByIdResponse>> Handle(
            GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            if (request.UserId == Guid.Empty)
                throw new ArgumentNullException(nameof(request.UserId));

            // fetch user from database
            var existingUser = await userService.Get(user =>
                user.Id == request.UserId && 
                !user.RemovedAtTicks.HasValue)
                .Include(user => user.UserRoles ?? Enumerable.Empty<UserRole>())
                .ThenInclude(userRole => userRole.Role)
                .Include(user => user.UserPermissions ?? Enumerable.Empty<UserPermission>())
                .ThenInclude(userPermission => userPermission.Permission)
                .FirstOrDefaultAsync(cancellationToken);

            if (existingUser == null)
                return Result<GetUserByIdResponse>
                    .Failure(UserErrors.NotFound(request.UserId));

            var response = new GetUserByIdResponse()
            {
                Id = existingUser.Id,
                FirstName = existingUser.FirstName,
                LastName = existingUser.LastName,
                UserName = existingUser.UserName,
                PhoneNumber = existingUser.PhoneNumber,
                IsPhoneNumberConfirmed = existingUser.IsPhoneNumberConfirmed,
                Email = existingUser.Email,
                IsEmailConfirmed = existingUser.IsEmailConfirmed,
                VerificationCode = existingUser.VerificationCode,
                Status = (int)existingUser.Status,
                StatusName = existingUser.Status.GetDescription(),
                ProfileImageName = existingUser.ProfileImageName,
                Roles = (existingUser.UserRoles ?? Enumerable.Empty<UserRole>())
                    .Select(role => new UserRoleDto()
                    {
                        Id = role.Id,
                        Name = role.Role.Name,
                        CreatedAt = role.CreatedAt.ToString(),
                        ModifiedAt = role.ModifiedAt.HasValue ?
                            role.ModifiedAt.Value.ToString() : ""
                    }).ToList(),
                Permissions = (existingUser.UserPermissions ?? Enumerable.Empty<UserPermission>())
                    .Select(permission => new UserPermissionDto()
                    {
                        Id = permission.Id,
                        Name = permission.Permission.Name,
                        SystemName = permission.Permission.SystemName,
                        CreatedAt = permission.CreatedAt.ToString(),
                        ModifiedAt = permission.ModifiedAt?.ToString()
                    }).ToList(),
                CreateAt = existingUser.CreatedAt.ToString(),
                ModifyAt = existingUser.ModifiedAt.HasValue
                    ? existingUser.ModifiedAt.Value.ToString() : ""
            };

            return Result<GetUserByIdResponse>.Success(response);
        }
    }

    public sealed class GetUserByIdResponse
    {
        public Guid Id { get; init; }
        public string? FirstName { get; init; }
        public string? LastName { get; init; }
        public string? UserName { get; init; }
        public string? PhoneNumber { get; init; }
        public bool IsPhoneNumberConfirmed { get; init; }
        public string? Email { get; init; }
        public bool IsEmailConfirmed { get; init; }
        public string? VerificationCode { get; init; }
        public int Status { get; init; }
        public string? StatusName { get; init; }
        public string? ProfileImageName { get; init; }
        public List<UserRoleDto> Roles { get; init; } = new();
        public List<UserPermissionDto> Permissions { get; init; } = new();
        public string? CreateAt { get; init; }
        public string? ModifyAt { get; init; }
    }

    public sealed class UserRoleDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? CreatedAt { get; init; }
        public string? ModifiedAt { get; init; }
    }

    public sealed class UserPermissionDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? SystemName { get; set; }
        public string? CreatedAt { get; init; }
        public string? ModifiedAt { get; init; }
    }
}
