using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Origin.Application.Common.Results;
using Origin.Application.Interfaces;
using Origin.Domain.Enums;
using Origin.Domain.Models;
using static Origin.Application.Features.Users.Queries.GetUserById;

namespace Origin.Application.Features.Users.Queries;

public sealed class ExistsAndActiveUser
{
    public record ExistsAndActiveUserQuery(Guid Id) : IRequest<Result<ExistsAndActiveUserResponse>>;

    public sealed class ExistsAndActiveUserHandler(IUserService userService)
        : IRequestHandler<ExistsAndActiveUserQuery, Result<ExistsAndActiveUserResponse>>
    {
        public async Task<Result<ExistsAndActiveUserResponse>> Handle(
            ExistsAndActiveUserQuery request, CancellationToken cancellationToken)
        {
            if (request.Id == Guid.Empty)
                throw new ArgumentNullException(nameof(request.Id));

            var existingUser = await userService.GetByIdAsync(request.Id);
            if (existingUser == null)
                return Result<ExistsAndActiveUserResponse>
                    .Failure(UserErrors.NotFound(request.Id));

            if (existingUser.RemovedAtTicks.HasValue)
                return Result<ExistsAndActiveUserResponse>
                    .Failure(UserErrors.NotFound(request.Id));

            if (existingUser.Status != UserStatus.Active)
                return Result<ExistsAndActiveUserResponse>
                    .Failure(UserErrors.Inactive);

            var response = new ExistsAndActiveUserResponse()
            {
                Id = request.Id
            };

            return Result<ExistsAndActiveUserResponse>.Success(response);
        }
    }

    public sealed class ExistsAndActiveUserResponse
    {
        public Guid Id { get; init; }
    }
}
