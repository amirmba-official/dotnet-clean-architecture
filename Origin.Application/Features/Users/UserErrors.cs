using System;
using System.Collections.Generic;
using System.Text;
using Origin.Application.Common;

namespace Origin.Application.Features.Users;

public static class UserErrors
{
    public static Error NotFound(Guid id) =>
        new("Users.NotFound", $"User with id {id} was not found.");

    public static Error NotFound(string phoneNumber) =>
        new("Users.NotFound", $"User with phone number {phoneNumber} was not found.");

    public static Error NotFoundModel(Guid id) =>
        new("Users.NotFoundModel", $"Model with id {id} was not found.");

    public static readonly Error InvalidId =
        new("Users.InvalidId", "User id is invalid.");

    public static readonly Error Inactive =
        new("Users.Inactive", "User has inactive status.");

    public static readonly Error Banned =
        new("Users.Banned", "User has ban status.");

    public static readonly Error PermissionDenied =
        new("Users.PermissionDenied", "You don't have permission to this page.");

    public static Error InvalidUserName(string userName) =>
        new("Users.InvalidUserName", $"Invalid username {userName}");

    public static readonly Error InvalidPhoneNumber =
        new("Users.InvalidPhoneNumber", "Invalid phone number.");

    public static readonly Error InvalidPassword =
        new("Users.InvalidPassword", "Invalid password.");

    public static readonly Error DuplicatedUserName =
        new("Users.DuplicatedUserName", "Username is duplicated.");

    public static readonly Error DuplicatedPhoneNumber =
        new("Users.DuplicatedPhoneNumber", "Phone number is duplicated.");

    public static readonly Error DuplicatedEmail =
        new("Users.DuplicatedEmail", "Email is duplicated.");
    public static Error FCMTokenAlreadyExists(string token) =>
        new("Users.FCMTokenAlreadyExists", $"FCM token '{token}' already exists.");
}