using Origin.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Origin.Domain.Models.Postgres;

[Table("User")]
public sealed class User : IdentityBaseEntity<Guid>
{
    public User(Guid id, string? firstName, string? lastName, string userName,
        string? phoneNumber, bool isPhoneNumberConfirmed, string? email, bool isEmailConfirmed,
        string? passwordHash, string? verificationCode, string? profileImageName, UserStatus status)
    {
        if (id == Guid.Empty)
            throw new ArgumentNullException(nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);

        Id = id;
        FirstName = firstName;
        LastName = lastName;
        UserName = userName;
        PhoneNumber = phoneNumber;
        IsPhoneNumberConfirmed = isPhoneNumberConfirmed;
        Email = email;
        IsEmailConfirmed = isEmailConfirmed;
        PasswordHash = passwordHash;
        VerificationCode = verificationCode;
        Status = status;
        ProfileImageName = profileImageName ?? "user-profile.webp";
    }

    [StringLength(32)]
    public string? FirstName { get; private set; }

    [StringLength(32)]
    public string? LastName { get; private set; }

    [Required]
    [StringLength(256)]
    public string UserName { get; private set; }

    [StringLength(15)]
    public string? PhoneNumber { get; private set; }

    [Required]
    public bool IsPhoneNumberConfirmed { get; private set; }

    [StringLength(256)]
    public string? Email { get; private set; }

    [Required]
    public bool IsEmailConfirmed { get; private set; }

    [StringLength(2048)]
    public string? PasswordHash { get; private set; }

    [StringLength(6)]
    public string? VerificationCode { get; private set; }

    [Required]
    [StringLength(92)]
    public string ProfileImageName { get; private set; }

    [Required]
    public UserStatus Status { get; private set; }

    // Relations
    public ICollection<UserRole>? UserRoles { get; private set; }
    public ICollection<UserPermission>? UserPermissions { get; private set; }
    public ICollection<UserRefreshToken>? UserRefreshTokens { get; private set; }

    public void Update(string? firstName, string? lastName, string userName,
        string? phoneNumber, string? email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);

        FirstName = firstName;
        LastName = lastName;
        UserName = userName;
        PhoneNumber = phoneNumber;
        Email = email;
    }

    public void UpdateProfile(string? firstName, string? lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public void SetVerificationCode(
        string verificationCode) => VerificationCode = verificationCode;

    public void ClearVerifyCode() => VerificationCode = null;

    public void ChangeStatus(UserStatus status) => Status = status;
}
