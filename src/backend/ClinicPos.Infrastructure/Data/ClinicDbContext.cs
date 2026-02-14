using ClinicPos.Core.Entities;
using ClinicPos.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicPos.Infrastructure.Data;

public class ClinicDbContext : DbContext
{
    private readonly ITenantService _tenantService;
    private readonly ICurrentUserService _currentUserService;

    public ClinicDbContext(DbContextOptions<ClinicDbContext> options, ITenantService tenantService, ICurrentUserService currentUserService) : base(options)
    {
        _tenantService = tenantService;
        _currentUserService = currentUserService;
    }

    public DbSet<Patient> Patients { get; set; }
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Branch> Branches { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Appointment> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Global Query Filter for Tenant Isolation
        modelBuilder.Entity<Patient>().HasQueryFilter(p => p.TenantId == _tenantService.GetCurrentTenantId());
        modelBuilder.Entity<Branch>().HasQueryFilter(b => b.TenantId == _tenantService.GetCurrentTenantId());
        modelBuilder.Entity<User>().HasQueryFilter(u => u.TenantId == _tenantService.GetCurrentTenantId());
        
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

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => new { u.TenantId, u.Username }).IsUnique();
            entity.Property(u => u.Username).IsRequired();
            entity.Property(u => u.Role).HasConversion<string>();
            
            // Many-to-Many with Branch
            entity.HasMany(u => u.Branches)
                  .WithMany()
                  .UsingEntity(j => j.ToTable("UserBranches"));
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasQueryFilter(a => a.TenantId == _tenantService.GetCurrentTenantId());
            entity.HasIndex(a => new { a.TenantId, a.PatientId, a.BranchId, a.StartAt }).IsUnique();
            entity.Property(a => a.TenantId).IsRequired();
            entity.Property(a => a.Status).HasConversion<string>();
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        var currentUserId = _currentUserService.UserId ?? "System"; // Fallback to System if no user (e.g. seeding)

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (string.IsNullOrEmpty(entry.Entity.TenantId) && !string.IsNullOrEmpty(tenantId))
                    {
                        entry.Entity.TenantId = tenantId;
                    }
                    // Audit Fields
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.CreatedBy = currentUserId;
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
