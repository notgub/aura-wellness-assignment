using System.Security.Claims;
using ClinicPos.Core.Interfaces;

namespace ClinicPos.Api.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? UserId => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
    public string? TenantId => _httpContextAccessor.HttpContext?.User?.FindFirstValue("tenantId");
}
