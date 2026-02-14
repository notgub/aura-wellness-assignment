using System;

namespace ClinicPos.Core.Entities;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public string TenantId { get; set; } = string.Empty;
}
