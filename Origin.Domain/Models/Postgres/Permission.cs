using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Origin.Domain.Models.Postgres;

[Table("Permission")]
public sealed class Permission : IdentityBaseEntity<Guid>
{
    public Permission(Guid id, string name, string systemName)
    {
        if (id == Guid.Empty)
            throw new ArgumentNullException(nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(systemName);

        Id = id;
        Name = name;
        SystemName = systemName;

        // set create date time
        var currentDateTime = DateTimeOffset.UtcNow;
        CreatedAt = currentDateTime;
        CreatedAtTicks = currentDateTime.Ticks;
    }

    [Required]
    [StringLength(128)]
    public string Name { get; private set; }

    [Required]
    [StringLength(256)]
    public string SystemName { get; private set; }

    // Relations
    public ICollection<UserPermission>? UserPermissions { get; private set; }
}
