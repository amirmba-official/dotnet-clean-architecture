using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Origin.Application.Interfaces;

namespace Origin.Application.Features.UserRoles.Queries;

public sealed class GetUserRolesById
{
    public record GetUserRolesByIdQuery(Guid UserId) : IRequest<IEnumerable<GetUserRolesByIdResponse>>;

    public sealed class GetUserRolesByIdHandler(IUserRoleService userRoleService)
        : IRequestHandler<GetUserRolesByIdQuery, IEnumerable<GetUserRolesByIdResponse>>
    {
        public async Task<IEnumerable<GetUserRolesByIdResponse>> Handle(
            GetUserRolesByIdQuery request, CancellationToken cancellationToken)
        {
            if (request.UserId == Guid.Empty)
                throw new ArgumentNullException(nameof(request.UserId));

            var userRoles = await userRoleService.GetUserRolesAsync(request.UserId, cancellationToken);

            return userRoles.Select(userRole => new GetUserRolesByIdResponse()
            {
                RoleName = userRole
            }).AsEnumerable();
        }
    }

    public sealed class GetUserRolesByIdResponse
    {
        public required string RoleName { get; init; }
    }
}
