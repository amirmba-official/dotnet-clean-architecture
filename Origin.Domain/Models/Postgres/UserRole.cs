using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Origin.Domain.Models.Postgres;

[Table("UserRole")]
public sealed class UserRole : IdentityBaseEntity<Guid>
{
    public UserRole(Guid id, Guid userId, Guid roleId)
    {
        if (id == Guid.Empty)
            throw new ArgumentNullException(nameof(id));
        if (userId == Guid.Empty)
            throw new ArgumentNullException(nameof(userId));
        if (roleId == Guid.Empty)
            throw new ArgumentNullException(nameof(roleId));

        Id = id;
        UserId = userId;
        RoleId = roleId;

        // set create date time
        var currentDateTime = DateTimeOffset.UtcNow;
        CreatedAt = currentDateTime;
        CreatedAtTicks = currentDateTime.Ticks;
    }

    [Required]
    [ForeignKey("User")]
    public Guid UserId { get; private set; }

    [Required]
    [ForeignKey("Role")]
    public Guid RoleId { get; private set; }

    // Relations
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}
