using ClinicPos.Core.Interfaces;
using Microsoft.AspNetCore.Http;

namespace ClinicPos.Api.Services; // Changed namespace

public class HeaderTenantService : ITenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private string? _forceTenantId;

    public HeaderTenantService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? GetCurrentTenantId()
    {
        if (!string.IsNullOrEmpty(_forceTenantId))
        {
            return _forceTenantId;
        }

        var context = _httpContextAccessor.HttpContext;
        if (context != null && context.Request.Headers.TryGetValue("X-Tenant-Id", out var tenantId))
        {
            return tenantId.ToString();
        }

        return null;
    }

    public void SetCurrentTenantId(string tenantId)
    {
        _forceTenantId = tenantId;
    }
}
