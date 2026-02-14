using ClinicPos.Core.Entities;
using ClinicPos.Infrastructure.Data;
using ClinicPos.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicPos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ClinicDbContext _context;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthController(ClinicDbContext context, IJwtTokenGenerator jwtTokenGenerator)
    {
        _context = context;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login(LoginDto dto)
    {
        // For login, we might need to ignore query filters to find user across tenants?
        // Or user must specify tenant?
        // Usually, email is unique system-wide OR unique per tenant.
        // My User entity has TenantId and Unique Index (TenantId, Username).
        // So user must provide TenantId to login? Or we find user by Email?
        // If email is unique per tenant, then we need to know WHICH tenant they are logging into.
        // Let's assume the client sends X-Tenant-Id header for login too, 
        // OR the Login DTO includes TenantId.
        
        // Let's try to find user by Username mostly. 
        // If username is not unique globally, we have a problem logging in without TenantId.
        // "Requests must include an authenticated identity".
        // Let's assume login requires TenantId header or field.
        
        // If we use the HeaderTenantService, the DbContext is already filtered.
        // So existing logic works if header is sent.
        
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
        
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            return Unauthorized("Invalid credentials");
        }

        var token = _jwtTokenGenerator.GenerateToken(user);
        return Ok(new { token });
    }
}

public class LoginDto
{
    public required string Username { get; set; }
    public required string Password { get; set; }
}
