using ClinicPos.Core.Entities;
using ClinicPos.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicPos.Infrastructure.Data;

public class ClinicDbContext : DbContext
{
    private readonly ITenantService _tenantService;

    public ClinicDbContext(DbContextOptions<ClinicDbContext> options, ITenantService tenantService) : base(options)
    {
        _tenantService = tenantService;
    }

    public DbSet<Patient> Patients { get; set; }
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Branch> Branches { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Global Query Filter for Tenant Isolation
        modelBuilder.Entity<Patient>().HasQueryFilter(p => p.TenantId == _tenantService.GetCurrentTenantId());
        modelBuilder.Entity<Branch>().HasQueryFilter(b => b.TenantId == _tenantService.GetCurrentTenantId());
        
        // Tenants table itself shouldn't necessarily be filtered by TenantId if we are looking up tenants, 
        // but for safety in this specific architecture where "Tenant data isolation is mandatory", 
        // we might want to be careful. However, usually we don't filter Tenant table by TenantId 
        // because we need to find the tenant first.
        // For this MVP, let's leave Tenant table unfiltered so we can validate existence.

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasIndex(p => new { p.TenantId, p.PhoneNumber }).IsUnique();
            entity.Property(p => p.FirstName).IsRequired();
            entity.Property(p => p.LastName).IsRequired();
            entity.Property(p => p.PhoneNumber).IsRequired();
            entity.Property(p => p.TenantId).IsRequired();
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (string.IsNullOrEmpty(entry.Entity.TenantId) && !string.IsNullOrEmpty(tenantId))
                    {
                        entry.Entity.TenantId = tenantId;
                    }
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
