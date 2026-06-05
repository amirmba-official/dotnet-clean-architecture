using System;

namespace Origin.Application.Models.UserPermission;

public class UserPermissionItem
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? SystemName { get; set; }
    public string? Description { get; set; }
}
