using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicPos.Core.Enums;

namespace ClinicPos.Core.Entities;

public class Appointment : BaseEntity
{
    [Required]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Required]
    public int BranchId { get; set; }
    public Branch? Branch { get; set; }

    [Required]
    public DateTime StartAt { get; set; }
    
    // We can keep EndAt or derive it. Let's keep it simple for now, maybe optional.
    public DateTime? EndAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

    public string? Notes { get; set; }
}
