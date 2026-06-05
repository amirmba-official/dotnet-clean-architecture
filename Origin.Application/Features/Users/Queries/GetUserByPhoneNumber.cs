using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Origin.Application.Common.Results;
using Origin.Application.Extensions;
using Origin.Application.Interfaces;
using Origin.Domain.Interfaces;
using Origin.Domain.Models;

namespace Origin.Application.Features.Users.Queries;

public sealed class GetUserByPhoneNumber
{
    public record GetUserByPhoneNumberQuery(string PhoneNumber): IRequest<Result<GetUserByPhoneNumberResponse>>;

    public sealed class GetUserByPhoneNumberHandler(IUserService userService)
        : IRequestHandler<GetUserByPhoneNumberQuery, Result<GetUserByPhoneNumberResponse>>
    {
        public async Task<Result<GetUserByPhoneNumberResponse>> Handle(GetUserByPhoneNumberQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
                throw new ArgumentNullException(nameof(request.PhoneNumber));

            // fetch user from database
            var existingUser = await userService.GetEntityByAsync(user =>
                user.PhoneNumber == request.PhoneNumber);
            if (existingUser == null)
                return Result<GetUserByPhoneNumberResponse>
                    .Failure(UserErrors.NotFound(request.PhoneNumber));

            var response = new GetUserByPhoneNumberResponse()
            {
                Id = existingUser.Id,
                UserName = existingUser.UserName,
                FirstName = existingUser.FirstName,
                LastName = existingUser.LastName,
                PhoneNumber = existingUser.PhoneNumber,
                IsPhoneNumberConfirmed = existingUser.IsPhoneNumberConfirmed,
                Email = existingUser.Email,
                IsEmailConfirmed = existingUser.IsEmailConfirmed,
                VerificationCode = existingUser.VerificationCode,
                Status = (int)existingUser.Status,
                StatusName = existingUser.Status.GetDescription(),
                ProfileImageName = existingUser.ProfileImageName,
                CreateAt = existingUser.CreatedAt.ToString(),
                ModifyAt = existingUser.ModifiedAt?.ToString()
            };

            return Result<GetUserByPhoneNumberResponse>.Success(response);
        }
    }

    public sealed class GetUserByPhoneNumberResponse
    {
        public Guid Id { get; init; }
        public string? UserName { get; init; }
        public string? FirstName { get; init; }
        public string? LastName { get; init; }
        public string? PhoneNumber { get; init; }
        public bool IsPhoneNumberConfirmed { get; init; }
        public string? Email { get; init; }
        public bool IsEmailConfirmed { get; init; }
        public string? VerificationCode { get; init; }
        public int Status { get; init; }
        public string? StatusName { get; init; }
        public string? ProfileImageName { get; init; }
        public string? CreateAt { get; init; }
        public string? ModifyAt { get; init; }
    }
}
