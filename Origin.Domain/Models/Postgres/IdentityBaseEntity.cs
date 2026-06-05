using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Origin.Domain.Models.Postgres;

public abstract class IdentityBaseEntity<TKey> : BaseEntity<TKey> where TKey : struct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public new TKey Id { get; set; }
}
