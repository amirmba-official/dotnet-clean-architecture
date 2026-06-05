using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Origin.Domain.Models.Postgres;

[Table("UserRefreshToken")]
public sealed class UserRefreshToken : IdentityBaseEntity<Guid>
{
    public UserRefreshToken(Guid id, Guid userId, string token, DateTimeOffset expiresAt)
    {
        if (id == Guid.Empty)
            throw new ArgumentNullException(nameof(id));
        if (userId == Guid.Empty)
            throw new ArgumentNullException(nameof(userId));
        if (string.IsNullOrWhiteSpace(token))
            throw new ArgumentNullException(nameof(token));

        Id = id;
        UserId = userId;
        Token = token;
        ExpiresAt = expiresAt;
        IsRevoked = false;

        // set create date time
        var currentDateTime = DateTimeOffset.UtcNow;
        CreatedAt = currentDateTime;
        CreatedAtTicks = currentDateTime.Ticks;
    }

    [Required]
    [ForeignKey("User")]
    public Guid UserId { get; private set; }

    [Required]
    public string? Token { get; private set; }

    [Required]
    public DateTimeOffset ExpiresAt { get; private set; }

    [Required]
    public bool IsRevoked { get; private set; } = false;

    public bool IsActive =>
        !IsRevoked && DateTimeOffset.UtcNow < ExpiresAt;

    // Relations
    public User User { get; private set; } = null!;

    public void Revoke()
    {
        var currentDateTime = DateTimeOffset.UtcNow;

        IsRevoked = true;
        ModifiedAt = currentDateTime;
        ModifiedAtTicks = currentDateTime.Ticks;
    }
}
