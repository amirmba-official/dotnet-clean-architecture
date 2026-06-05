using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Origin.Domain.Models.Postgres;

[Table("UserPermission")]
public sealed class UserPermission : IdentityBaseEntity<Guid>
{
    public UserPermission(Guid id, Guid userId, Guid permissionId)
    {
        if (id == Guid.Empty)
            throw new ArgumentNullException(nameof(id));
        if (userId == Guid.Empty)
            throw new ArgumentNullException(nameof(userId));
        if (permissionId == Guid.Empty)
            throw new ArgumentNullException(nameof(permissionId));

        Id = id;
        UserId = userId;
        PermissionId = permissionId;

        // set create date time
        var currentDateTime = DateTimeOffset.UtcNow;
        CreatedAt = currentDateTime;
        CreatedAtTicks = currentDateTime.Ticks;
    }

    [Required]
    [ForeignKey("User")]
    public Guid UserId { get; private set; }

    [Required]
    [ForeignKey("Permission")]
    public Guid PermissionId { get; private set; }

    // Relations
    public User User { get; private set; } = null!;
    public Permission Permission { get; private set; } = null!;
}
