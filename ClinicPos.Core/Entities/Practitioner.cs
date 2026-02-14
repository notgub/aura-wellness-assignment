using System.ComponentModel.DataAnnotations;

namespace ClinicPos.Core.Entities;

public class Practitioner
{
    public int Id { get; set; }

    [Required]
    public string TenantId { get; set; } = string.Empty;

    [Required]
    public string Name { get; set; } = string.Empty;

    public string Specialty { get; set; } = string.Empty;
}
