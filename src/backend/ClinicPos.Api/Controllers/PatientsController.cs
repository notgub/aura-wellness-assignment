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
    private readonly ICacheService _cacheService;

    public PatientsController(ClinicDbContext context, ITenantService tenantService, ICacheService cacheService)
    {
        _context = context;
        _tenantService = tenantService;
        _cacheService = cacheService;
    }

    [HttpGet]
    [Authorize(Policy = "CanViewPatient")]
    public async Task<ActionResult<IEnumerable<Patient>>> GetPatients([FromQuery] int? branchId)
    {
        // Cache Key: patients:list:{branchId} or patients:list:all
        var cacheKey = branchId.HasValue ? $"patients:list:{branchId}" : "patients:list:all";
        
        // Try Get from Cache
        var cachedPatients = await _cacheService.GetAsync<IEnumerable<Patient>>(cacheKey);
        if (cachedPatients != null)
        {
            return Ok(cachedPatients);
        }

        var query = _context.Patients.AsQueryable();

        if (branchId.HasValue)
        {
            query = query.Where(p => p.PrimaryBranchId == branchId);
        }

        var patients = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();

        // Set Cache
        await _cacheService.SetAsync(cacheKey, patients);

        return Ok(patients);
    }

    [HttpPost]
    [Authorize(Policy = "CanCreatePatient")]
    public async Task<ActionResult<Patient>> CreatePatient(CreatePatientDto dto)
    {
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
        };

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        // Invalidate Cache (All lists for this tenant)
        // We use the scoped prefix "patients:list" to remove "patients:list:all", "patients:list:1", etc.
        await _cacheService.RemoveByPrefixAsync("patients:list");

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
