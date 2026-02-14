using System;
using System.Collections.Generic;

namespace ClinicPos.Core.Entities;

public class Branch : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    
    // Establishing relationship logic: A branch belongs to a tenant
    // BaseEntity already has TenantId, but we might want navigation property
    public Tenant? Tenant { get; set; }
}
