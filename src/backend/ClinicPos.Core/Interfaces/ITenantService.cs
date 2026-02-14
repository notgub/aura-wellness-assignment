namespace ClinicPos.Core.Interfaces;

public interface ITenantService
{
    string? GetCurrentTenantId();
    void SetCurrentTenantId(string tenantId);
}
