using MediatR;
using Microsoft.EntityFrameworkCore;
using Origin.Application.Common;
using Origin.Application.Common.Results;
using Origin.Application.Extensions;
using Origin.Application.Interfaces;
using Origin.Application.Services;
using Origin.Application.Utils;
using Origin.Domain.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Origin.Domain.Models.Postgres;

namespace Origin.Application.Features.Users.Queries;

public sealed class GetPagedUsers
{
    public record GetPagedUsersQuery(string? Search, string? Order,
        string? StartDate = "", string? EndDate = "",
        int Status = -1, int Page = 1, int PageSize = 10) : IRequest<Result<PaginationResult<List<GetPagedUsersResponse>>>>;

    public sealed class GetPagedUsersHandler(
        IUserService userService,
        ICurrentUserService currentUserService)
        : IRequestHandler<GetPagedUsersQuery, Result<PaginationResult<List<GetPagedUsersResponse>>>>
    {
        public async Task<Result<PaginationResult<List<GetPagedUsersResponse>>>> Handle(
            GetPagedUsersQuery request, CancellationToken cancellationToken)
        {
            // check user permission to allow get users list
            if (!currentUserService.HasPermission(UserPermissionHelper.LIST_USER))
                return Result<PaginationResult<
                List<GetPagedUsersResponse>>>.Failure(UserErrors.PermissionDenied);

            if (!string.IsNullOrWhiteSpace(request.Order))
            {
                if (!request.Order.Equals("asc", StringComparison.OrdinalIgnoreCase) &&
                    !request.Order.Equals("desc", StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentOutOfRangeException(nameof(request.Order));
            }

            var users =
                userService.Get(user => !user.RemovedAtTicks.HasValue)
                .Include(user => user.UserRoles ?? Enumerable.Empty<UserRole>())
                .ThenInclude(userRole => userRole.Role)
                .Include(user => user.UserPermissions ?? Enumerable.Empty<UserPermission>())
                .ThenInclude(userPermission => userPermission.Permission)
                .AsNoTracking();

            // filter by date range
            if (!string.IsNullOrWhiteSpace(request.StartDate))
            {
                var startDate = DateTime.Parse(request.StartDate, CultureInfo.InvariantCulture);
                var startUtc = new DateTimeOffset(startDate, TimeSpan.Zero);

                users = users.Where(user => user.CreatedAt >= startUtc);
            }

            if (!string.IsNullOrWhiteSpace(request.EndDate))
            {
                var endDate = DateTime.Parse(request.EndDate, CultureInfo.InvariantCulture);
                var endUtc = new DateTimeOffset(endDate, TimeSpan.Zero);

                users = users.Where(user => user.CreatedAt < endUtc);
            }

            // filter by payment status
            if (request.Status > -1)
                users = users.Where(user => (int)user.Status == request.Status);

            // search and filter
            if (!string.IsNullOrEmpty(request.Search))
            {
                users = users.Where(user =>
                    (user.FirstName != null &&
                        user.FirstName.Contains(request.Search)) ||
                    (user.LastName != null &&
                        user.LastName.Contains(request.Search)) ||
                    (user.UserName.Contains(request.Search)) ||
                    (user.PhoneNumber != null &&
                        user.PhoneNumber.Contains(request.Search)) ||
                    (user.Email != null &&
                        user.Email.Contains(request.Search))
                    );
            }

            // process order
            var order = string.IsNullOrWhiteSpace(request.Order)
                ? PagingCoreOrderType.DESC : request.Order.Equals("asc", StringComparison.OrdinalIgnoreCase)
                ? PagingCoreOrderType.ASC : PagingCoreOrderType.DESC;

            var pagedResult = await users
                .ToPagedList(
                    page: request.Page,
                    perPage: request.PageSize,
                    order: order,
                    orderBy: user => user.CreatedAtTicks,
                    selector: user => new GetPagedUsersResponse()
                    {
                        Id = user.Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        UserName = user.UserName,
                        PhoneNumber = user.PhoneNumber,
                        IsPhoneNumberConfirmed = user.IsPhoneNumberConfirmed,
                        Email = user.Email,
                        IsEmailConfirmed = user.IsEmailConfirmed,
                        VerificationCode = user.VerificationCode,
                        Status = (int)user.Status,
                        StatusName = user.Status.GetDescription(),
                        ProfileImageName = user.ProfileImageName,
                        Roles = (user.UserRoles ?? Enumerable.Empty<UserRole>())
                            .Select(role => new PagedUserRoleDto()
                            {
                                Id = role.Id,
                                Name = role.Role.Name,
                                CreatedAt = role.CreatedAt.ToString(),
                                ModifiedAt = role.ModifiedAt.HasValue ?
                                    role.ModifiedAt.Value.ToString() : ""
                            }).ToList(),
                        Permissions = (user.UserPermissions ?? Enumerable.Empty<UserPermission>())
                            .Select(permission => new PagedUserPermissionDto()
                            {
                                Id = permission.Id,
                                Name = permission.Permission.Name,
                                SystemName = permission.Permission.SystemName,
                                CreatedAt = permission.CreatedAt.ToString(),
                                ModifiedAt = permission.ModifiedAt.HasValue ?
                                    permission.ModifiedAt.Value.ToString() : ""
                            }).ToList(),
                        CreatedAt = user.CreatedAt.ToString(),
                        ModifiedAt = user.ModifiedAt.HasValue
                            ? user.ModifiedAt.Value.ToString() : ""
                    }
                );

            return Result<PaginationResult<
                List<GetPagedUsersResponse>>>.Success(pagedResult);
        }
    }

    public sealed class GetPagedUsersResponse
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
        public List<PagedUserRoleDto> Roles { get; init; } = new();
        public List<PagedUserPermissionDto> Permissions { get; init; } = new();
        public string? CreatedAt { get; init; }
        public string? ModifiedAt { get; init; }
    }

    public sealed class PagedUserRoleDto
    {
        public Guid Id { get; init; }
        public string? Name { get; init; }
        public string? CreatedAt { get; init; }
        public string? ModifiedAt { get; init; }
    }

    public sealed class PagedUserPermissionDto
    {
        public Guid Id { get; init; }
        public string? Name { get; init; }
        public string? SystemName { get; init; }
        public string? CreatedAt { get; init; }
        public string? ModifiedAt { get; init; }
    }
}
