using System;

namespace ClinicPos.Core.Interfaces;

public interface IAuditableEntity
{
    DateTime CreatedAt { get; set; }
    string CreatedBy { get; set; }
}
