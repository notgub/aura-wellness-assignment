using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClinicPos.Core.Entities;

public class Tenant
{
    [Key]
    public string Id { get; set; } = string.Empty; // e.g. "tenant-a"
    public string Name { get; set; } = string.Empty;
    public ICollection<Branch> Branches { get; set; } = new List<Branch>();
}
