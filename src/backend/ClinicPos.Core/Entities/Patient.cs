using System;

namespace ClinicPos.Core.Entities;

public class Patient : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Optional: Primary Branch
    public int? PrimaryBranchId { get; set; }
    public Branch? PrimaryBranch { get; set; }
}
