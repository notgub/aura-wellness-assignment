using ClinicPos.Api.Services; // Ensure this using exists if needed, but normally Program.cs implicit usings might cover it if in same project, but let's be explicit.
using ClinicPos.Core.Interfaces;
using ClinicPos.Infrastructure.Data;
// using ClinicPos.Infrastructure.Services; // Removed as it's now in API
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Infrastructure
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantService, HeaderTenantService>();

// Database
// Note: In a real app, connection string should come from config. 
// For this test, we can use a fixed one or read from standard Location.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
                       ?? "Host=localhost;Port=5433;Database=clinic_pos;Username=postgres;Password=password";

builder.Services.AddDbContext<ClinicDbContext>(options =>
    options.UseNpgsql(connectionString));

// CORS for Frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClient", policy =>
    {
        policy.WithOrigins("http://localhost:3000") // Next.js default port
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowClient");

app.UseAuthorization();

app.MapControllers();

// Apply migrations on startup (for MVP convenience)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
    // Wait for DB to be ready in Docker? Maybe. 
    // Usually we just run MigrateAsync.
    try 
    {
        await db.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        // Log error or ignore if purely connectivity issue at start
        Console.WriteLine($"Migration failed: {ex.Message}");
    }
}

app.Run();
