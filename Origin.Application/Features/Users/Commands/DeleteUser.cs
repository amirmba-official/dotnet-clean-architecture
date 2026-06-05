using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Origin.Application.Common.Results;
using Origin.Application.Interfaces;
using Origin.Domain.Interfaces;

namespace Origin.Application.Features.Users.Commands;

public sealed class DeleteUser
{
    public record DeleteUserCommand(Guid UserId) : IRequest<Result<DeleteUserResponse>>;

    public sealed class DeleteUserHandler(
        IUserService userService,
        IUnitOfWork unitOfWork) : IRequestHandler<DeleteUserCommand, Result<DeleteUserResponse>>
    {
        public async Task<Result<DeleteUserResponse>> Handle(
            DeleteUserCommand request, CancellationToken cancellationToken)
        {
            if (request.UserId == Guid.Empty)
                throw new ArgumentNullException(nameof(request.UserId));

            // get existing user from database by id
            var existingUser = await userService.GetEntityByAsync(user =>
                user.Id == request.UserId &&
                !user.RemovedAtTicks.HasValue);

            if (existingUser == null)
                return Result<DeleteUserResponse>
                    .Failure(UserErrors.NotFound(request.UserId));

            // set remove flags for existing user
            existingUser.SoftRemove();

            // save changes into database
            await unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new DeleteUserResponse()
            {
                Id = request.UserId
            };

            return Result<DeleteUserResponse>.Success(response);
        }
    }

    public sealed class DeleteUserResponse
    {
        public Guid Id { get; init; }
    }
}
