using ClinicPos.Core.Entities;
using ClinicPos.Core.Enums;
using ClinicPos.Core.Interfaces;
using ClinicPos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicPos.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ClinicDbContext context, ITenantService tenantService)
    {
        // Define tenants to seed
        var tenants = new[] { "tenant-a", "tenant-b" };

        foreach (var tenantId in tenants)
        {
            // Set context so EF Core Global Filter allows adding/checking these entities
            tenantService.SetCurrentTenantId(tenantId);

            // 1. Ensure Tenant exists (if we had a Tenants table that mattered for auth/existence)
            // Since we assume simple string ID for this MVP and just use it, we 'create' it by virtue of using it.
            // But let's check if we want to store metadata in Tenants table.
            // The Tenants table is NOT filtered by TenantId in DbContext (comment says so).
            // Wait, I added `modelBuilder.Entity<Tenant>().HasQueryFilter...`? 
            // Let's check DbContext.
            // No, I only added filters for Patient, Branch, User.
            // So we can check Tenants globally.
            
            var tenant = await context.Tenants.IgnoreQueryFilters().FirstOrDefaultAsync(t => t.Id == tenantId);
            if (tenant == null)
            {
                tenant = new Tenant { Id = tenantId, Name = $"Wellness Clinic {tenantId.ToUpper()}" };
                context.Tenants.Add(tenant);
            }

            // 2. Branches
            var branchNames = new[] { "Downtown", "Uptown" };
            foreach (var name in branchNames)
            {
                if (!await context.Branches.IgnoreQueryFilters().AnyAsync(b => b.TenantId == tenantId && b.Name == name))
                {
                    context.Branches.Add(new Branch { Name = name, Location = $"{name} St", TenantId = tenantId });
                }
            }
            
            await context.SaveChangesAsync(); // Save so branches get IDs if needed

            // 3. Users (Admin, User, Viewer)
            // Password for all: "password"
            var roles = new[] { Role.Admin, Role.User, Role.Viewer };
            
            foreach (var role in roles)
            {
                var username = $"{role.ToString().ToLower()}@{tenantId}.com"; // e.g. admin@tenant-a.com
                
                if (!await context.Users.IgnoreQueryFilters().AnyAsync(u => u.TenantId == tenantId && u.Username == username))
                {
                    var user = new User
                    {
                        Username = username,
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
                        Role = role,
                        TenantId = tenantId
                    };
                    context.Users.Add(user);
                }
            }
            
            await context.SaveChangesAsync();
        }
    }
}
