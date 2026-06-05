using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Origin.Application.Interfaces;

namespace Origin.Application.Features.UserPermissions.Queries;

public sealed class GetUserPermissionsById
{
    public record GetUserPermissionsByIdQuery(Guid UserId) : IRequest<IEnumerable<GetUserPermissionsByIdResponse>>;

    public sealed class GetUserPermissionsByIdHandler(IUserPermissionService userPermissionService)
        : IRequestHandler<GetUserPermissionsByIdQuery, IEnumerable<GetUserPermissionsByIdResponse>>
    {
        public async Task<IEnumerable<GetUserPermissionsByIdResponse>> Handle(
            GetUserPermissionsByIdQuery request, CancellationToken cancellationToken)
        {
            if (request.UserId == Guid.Empty)
                throw new ArgumentNullException(nameof(request.UserId));

            var userPermissions = await userPermissionService
                .GetUserPermissionsAsync(request.UserId, cancellationToken);

            return userPermissions.Select(userPermission => new GetUserPermissionsByIdResponse()
            {
                PermissionSystemName = userPermission.SystemName ?? ""
            }).AsEnumerable();
        }
    }

    public sealed class GetUserPermissionsByIdResponse
    {
        public required string PermissionSystemName { get; set; }
    }
}
