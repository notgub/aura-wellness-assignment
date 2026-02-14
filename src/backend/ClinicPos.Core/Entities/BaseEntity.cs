using ClinicPos.Core.Interfaces;

namespace ClinicPos.Core.Entities;

public abstract class BaseEntity : IAuditableEntity
{
    public int Id { get; set; }
    public string TenantId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}
