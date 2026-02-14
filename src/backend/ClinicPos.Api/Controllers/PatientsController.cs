using ClinicPos.Core.Entities;
using ClinicPos.Core.Interfaces;
using ClinicPos.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicPos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] 
public class PatientsController : ControllerBase
{
    private readonly ClinicDbContext _context;
    private readonly ITenantService _tenantService;

    public PatientsController(ClinicDbContext context, ITenantService tenantService)
    {
        _context = context;
        _tenantService = tenantService;
    }

    [HttpGet]
    [Authorize(Policy = "CanViewPatient")]
    public async Task<ActionResult<IEnumerable<Patient>>> GetPatients([FromQuery] int? branchId)
    {
        var query = _context.Patients.AsQueryable();

        if (branchId.HasValue)
        {
            // Optional filter by BranchId
            // Note: In MVP, we might treat PrimaryBranchId as the branch filter
            query = query.Where(p => p.PrimaryBranchId == branchId);
        }

        // Sort by CreatedAt DESC
        var patients = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();

        return Ok(patients);
    }

    [HttpPost]
    [Authorize(Policy = "CanCreatePatient")]
    public async Task<ActionResult<Patient>> CreatePatient(CreatePatientDto dto)
    {
        // TenantId is automatically handled by DbContext.SaveChangesAsync, 
        // but we need to ensure unique phone number within tenant.
        // The unique index in DbContext handles the constraint, 
        // but we should fail gracefully or check before.
        
        // Let's check manually for clearer error message
        var currentTenantId = _tenantService.GetCurrentTenantId();
        if (string.IsNullOrEmpty(currentTenantId))
        {
            return BadRequest("Tenant ID is missing.");
        }

        var exists = await _context.Patients.AnyAsync(p => p.PhoneNumber == dto.PhoneNumber);
        if (exists)
        {
            return Conflict(new { message = "Phone number already exists in this tenant." });
        }

        var patient = new Patient
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber,
            PrimaryBranchId = dto.PrimaryBranchId,
            CreatedAt = DateTime.UtcNow
            // TenantId set by DbContext
        };

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPatients), new { id = patient.Id }, patient);
    }
}

public class CreatePatientDto
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string PhoneNumber { get; set; }
    public int? PrimaryBranchId { get; set; }
}
