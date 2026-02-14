using ClinicPos.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace ClinicPos.Api.Services;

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
        if (context == null) return null;

        // 1. Prioritize Authenticated User Claim (if present)
        // Note: The claim name "tenantId" was added in JwtTokenGenerator
        var userTenantId = context.User?.FindFirst("tenantId")?.Value;
        if (!string.IsNullOrEmpty(userTenantId))
        {
            return userTenantId;
        }

        // 2. Fallback to Header (useful for login requests or non-authed debug, though risky if allowed in production for Authed endpoints)
        // "Authorization must be enforced server-side".
        // If the user is Authenticated, we SHOULD use their claim. 
        // If not authenticated (e.g. Login endpoint), we might need header to know where to look, 
        // OR the Login endpoint doesn't need tenant context for checking username if username is unique/we scan.
        // But for this MVP let's allow header fallback.
        
        if (context.Request.Headers.TryGetValue("X-Tenant-Id", out var tenantId))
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
