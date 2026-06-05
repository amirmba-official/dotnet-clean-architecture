using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Origin.Domain.Models.Postgres;

public abstract class BaseEntity<TKey> where TKey : struct
{
    [Key]
    public TKey Id { get; set; }

    [Required]
    public DateTimeOffset CreatedAt { get; set; }

    [Required]
    public long? CreatedAtTicks { get; set; }

    public DateTimeOffset? ModifiedAt { get; set; }

    public long? ModifiedAtTicks { get; set; }

    public DateTimeOffset? RemovedAt { get; set; }

    public long? RemovedAtTicks { get; set; }

    [StringLength(1024)]
    public string? ActionDescription { get; set; }

    public void UpdateModifyDateTime()
    {
        // set current date time
        var currentDatetime = DateTimeOffset.UtcNow;
        ModifiedAt = currentDatetime;
        ModifiedAtTicks = currentDatetime.Ticks;
    }

    public void SoftRemove()
    {
        // set current date time
        var currentDateTime = DateTimeOffset.UtcNow;
        RemovedAt = currentDateTime;
        RemovedAtTicks = currentDateTime.Ticks;
    }
}
