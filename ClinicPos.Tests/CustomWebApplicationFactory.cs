using ClinicPos.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System.Linq;

namespace ClinicPos.Tests;

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            var myConfiguration = new Dictionary<string, string>
            {
                {"ConnectionStrings:DefaultConnection", "Host=localhost;Database=TestDb;Username=postgres;Password=password"},
                {"Jwt:Secret", "super-secret-key-that-should-be-in-env-vars-for-production-usage-minimum-32-chars"},
                {"Jwt:Issuer", "ClinicPos"},
                {"Jwt:Audience", "ClinicPosClient"}
            };
            config.AddInMemoryCollection(myConfiguration!);
        });

        builder.ConfigureServices(services =>
        {
            Console.WriteLine("CustomWebApplicationFactory: ConfigureServices started.");
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ClinicDbContext>));

            if (descriptor != null)
            {
                Console.WriteLine("CustomWebApplicationFactory: Removing existing DbContext options.");
                services.Remove(descriptor);
            }
            else
            {
                Console.WriteLine("CustomWebApplicationFactory: Existing DbContext options NOT FOUND.");
            }

            services.AddDbContext<ClinicDbContext>(options =>
            {
                options.UseInMemoryDatabase("InMemoryDbForTesting");
            });
            Console.WriteLine("CustomWebApplicationFactory: Added InMemory Database.");

            // Ensure schema is created
            var sp = services.BuildServiceProvider();
            using (var scope = sp.CreateScope())
            {
                var scopedServices = scope.ServiceProvider;
                try 
                {
                    var db = scopedServices.GetRequiredService<ClinicDbContext>();
                    db.Database.EnsureCreated();
                    Console.WriteLine("CustomWebApplicationFactory: Database.EnsureCreated() success.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"CustomWebApplicationFactory: Error creating DB: {ex}");
                }
            }
        });
    }
}
