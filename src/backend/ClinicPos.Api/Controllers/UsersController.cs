using ClinicPos.Core.Entities;
using ClinicPos.Core.Enums;
using ClinicPos.Core.Interfaces;
using ClinicPos.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicPos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")] // Only Admins can manage users
public class UsersController : ControllerBase
{
    private readonly ClinicDbContext _context;
    private readonly ITenantService _tenantService;

    public UsersController(ClinicDbContext context, ITenantService tenantService)
    {
        _context = context;
        _tenantService = tenantService;
    }

    [HttpPost]
    public async Task<ActionResult<User>> CreateUser(CreateUserDto dto)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (string.IsNullOrEmpty(tenantId)) return BadRequest("Tenant context required");

        if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
        {
            return Conflict("User already exists in this tenant");
        }

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role,
            TenantId = tenantId
        };

        if (dto.BranchIds != null && dto.BranchIds.Any())
        {
            var branches = await _context.Branches.Where(b => dto.BranchIds.Contains(b.Id)).ToListAsync();
            user.Branches = branches;
        }

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(new { user.Id, user.Username, user.Role });
    }
}

public class CreateUserDto
{
    public required string Username { get; set; }
    public required string Password { get; set; }
    public Role Role { get; set; }
    public List<int>? BranchIds { get; set; }
}
