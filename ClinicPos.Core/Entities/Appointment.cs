using System.ComponentModel.DataAnnotations;
using ClinicPos.Core.Enums;

namespace ClinicPos.Core.Entities;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    public string TenantId { get; set; } = string.Empty;

    [Required]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Required]
    public int ServiceId { get; set; }
    public Service? Service { get; set; }

    [Required]
    public int PractitionerId { get; set; }
    public Practitioner? Practitioner { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    [Required]
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

    public string? Notes { get; set; }
}
