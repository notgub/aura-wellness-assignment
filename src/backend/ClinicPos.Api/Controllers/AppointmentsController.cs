using ClinicPos.Core.Entities;
using ClinicPos.Infrastructure.Data;
using ClinicPos.Infrastructure.Services;
using ClinicPos.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicPos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly ClinicDbContext _context;
    private readonly IMessagePublisher _publisher;
    private readonly ITenantService _tenantService;

    public AppointmentsController(ClinicDbContext context, IMessagePublisher publisher, ITenantService tenantService)
    {
        _context = context;
        _publisher = publisher;
        _tenantService = tenantService;
    }

    [HttpPost]
    public async Task<ActionResult<Appointment>> CreateAppointment(CreateAppointmentDto dto)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (string.IsNullOrEmpty(tenantId)) return BadRequest("TenantId is missing.");

        var appointment = new Appointment
        {
            TenantId = tenantId,
            BranchId = dto.BranchId,
            PatientId = dto.PatientId,
            StartAt = dto.StartAt.ToUniversalTime(), // Ensure UTC
            Notes = dto.Notes
        };

        try
        {
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            // Publish Event
            var evt = new AppointmentCreatedEvent
            {
                AppointmentId = appointment.Id,
                TenantId = tenantId,
                PatientId = appointment.PatientId,
                BranchId = appointment.BranchId,
                StartAt = appointment.StartAt,
                CreatedAt = appointment.CreatedAt
            };

            // Queue name "appointments"
            _publisher.Publish("appointments", evt);

            return CreatedAtAction(nameof(GetAppointment), new { id = appointment.Id }, appointment);
        }
        catch (DbUpdateException ex)
        {
            // Check for unique constraint violation (Postgres code 23505)
            if (ex.InnerException is Npgsql.PostgresException pgEx && pgEx.SqlState == "23505")
            {
                return Conflict("Double booking detected: Patient already has an appointment at this time and branch.");
            }
            throw;
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Appointment>> GetAppointment(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment == null) return NotFound();
        return appointment;
    }
}

public class CreateAppointmentDto
{
    public int BranchId { get; set; }
    public int PatientId { get; set; }
    public DateTime StartAt { get; set; }
    public string? Notes { get; set; }
}

public class AppointmentCreatedEvent
{
    public int AppointmentId { get; set; }
    public string TenantId { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public int BranchId { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
