using System.ComponentModel.DataAnnotations;

namespace ClinicPos.Core.Entities;

public class Service
{
    public int Id { get; set; }
    
    [Required]
    public string TenantId { get; set; } = string.Empty;

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int DurationMinutes { get; set; } // e.g. 30, 60

    [Required]
    public decimal Price { get; set; }
}
