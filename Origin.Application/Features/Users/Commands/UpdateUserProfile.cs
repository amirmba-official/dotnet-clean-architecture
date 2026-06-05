using MediatR;
using Origin.Application.Common.Results;
using Origin.Application.Interfaces;
using Origin.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Origin.Application.Features.Users.Commands;

public sealed class UpdateUserProfile
{
    public record UpdateUserProfileCommand(string FirstName, string? LastName) : IRequest<Result<UpdateUserProfileResponse>>;

    public sealed class UpdateUserProfileHandler(
        IUserService userService,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork) : IRequestHandler<UpdateUserProfileCommand, Result<UpdateUserProfileResponse>>
    {
        public async Task<Result<UpdateUserProfileResponse>> Handle(
            UpdateUserProfileCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName))
                throw new ArgumentNullException(nameof(request.FirstName));

            // get current user
            var currentUser = await userService.GetEntityByAsync(user =>
                user.Id == currentUserService.UserId &&
                !user.RemovedAtTicks.HasValue);

            if (currentUser == null)
                return Result<UpdateUserProfileResponse>
                    .Failure(UserErrors.NotFound(currentUserService.UserId));

            // update user profile data
            currentUser.UpdateProfile(request.FirstName, request.LastName);

            // set update date time
            currentUser.UpdateModifyDateTime();

            // update user data
            await userService.UpdateAsync(currentUser);

            // save changes into database
            await unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new UpdateUserProfileResponse()
            {
                Id = currentUser.Id
            };

            return Result<UpdateUserProfileResponse>.Success(response);
        }
    }

    public sealed class UpdateUserProfileResponse
    {
        public Guid Id { get; init; }
    }
}