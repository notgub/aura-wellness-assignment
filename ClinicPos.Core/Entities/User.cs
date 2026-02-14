using ClinicPos.Core.Enums;
using System.Collections.Generic;

namespace ClinicPos.Core.Entities;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty; // Email
    public string PasswordHash { get; set; } = string.Empty;
    public Role Role { get; set; }

    // User belongs to a specific tenant
    // BaseEntity has TenantId

    // User can be associated with multiple branches *within* that tenant
    public ICollection<Branch> Branches { get; set; } = new List<Branch>();
}
