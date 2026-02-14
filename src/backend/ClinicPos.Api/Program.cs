using ClinicPos.Api.Services; 
using ClinicPos.Core.Interfaces;
using ClinicPos.Infrastructure.Data;
using ClinicPos.Infrastructure.Services; // Ensure this is here for IJwtTokenGenerator
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
// using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Text;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger with JWT Support
builder.Services.AddSwaggerGen(c =>
{
    // c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    // {
    //     Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
    //     Name = "Authorization",
    //     In = ParameterLocation.Header,
    //     Type = SecuritySchemeType.ApiKey,
    //     Scheme = "Bearer"
    // });
    // 
    // c.AddSecurityRequirement(new OpenApiSecurityRequirement
    // {
    //     {
    //         new OpenApiSecurityScheme
    //         {
    //             Reference = new OpenApiReference
    //             {
    //                 Type = ReferenceType.SecurityScheme,
    //                 Id = "Bearer"
    //             }
    //         },
    //         new string[] {}
    //     }
    // });
});

// Infrastructure
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantService, HeaderTenantService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
// Redis & Caching
var redisConnection = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = redisConnection;
});
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnection));
builder.Services.AddScoped<ICacheService, RedisCacheService>();

// RabbitMQ Service
builder.Services.AddSingleton<IMessagePublisher>(sp => new RabbitMqService("rabbitmq"));

// Auth
var secretKey = builder.Configuration["Jwt:Secret"] ?? "super-secret-key-that-should-be-in-env-vars-for-production-usage-minimum-32-chars";
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "ClinicPos",
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "ClinicPosClient",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdmin", policy => policy.RequireRole("Admin"));
    // CanCreatePatient: Admin OR User
    options.AddPolicy("CanCreatePatient", policy => policy.RequireRole("Admin", "User"));
    // CanViewPatient: Admin OR User OR Viewer
    options.AddPolicy("CanViewPatient", policy => policy.RequireRole("Admin", "User", "Viewer"));
});

// Database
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

app.UseAuthentication(); // Must be before Authorization
app.UseAuthorization();

app.MapControllers();

// Apply migrations on startup (for MVP convenience) & SEED DATA
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
    var tenantService = scope.ServiceProvider.GetRequiredService<ITenantService>();
    try 
    {
        if (db.Database.IsRelational())
        {
            await db.Database.MigrateAsync();
        }
        
        await ClinicPos.Infrastructure.Data.DataSeeder.SeedAsync(db, tenantService);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Migration/Seeding failed: {ex.Message}");
    }
}

app.Run();
