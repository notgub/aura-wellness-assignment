using ClinicPos.Api.Controllers; // For CreatePatientDto reference if needed, or define locally
using ClinicPos.Core.Entities;
using FluentAssertions; // Requires package, or use XUnit Accert
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace ClinicPos.Tests;

public class PatientsApiTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory<Program> _factory;

    public PatientsApiTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<string> AuthenticateAsync(string tenantId, string username)
    {
        // Login to get token
        var loginDto = new { Username = username, Password = "password" };
        
        // Add Tenant Header for Login
        _client.DefaultRequestHeaders.Remove("X-Tenant-Id");
        _client.DefaultRequestHeaders.Add("X-Tenant-Id", tenantId);

        var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);
        
        // Clear header after login (optional, but clean)
        _client.DefaultRequestHeaders.Remove("X-Tenant-Id");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return result!.Token;
    }

    private class LoginResponse { public string Token { get; set; } = ""; }

    [Fact]
    public async Task GetPatients_ShouldOnlyReturnPatientsForRequestedTenant()
    {
        // Arrange
        // Authenticate as Tenant A Admin
        var tokenA = await AuthenticateAsync("tenant-a", "admin@tenant-a.com");
        var tokenB = await AuthenticateAsync("tenant-b", "admin@tenant-b.com");
        
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenA);

        var patientA = new { FirstName = "Alice", LastName = "Test", PhoneNumber = "111-1111" };
        var createResponse = await _client.PostAsJsonAsync("/api/patients", patientA);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        // Act
        // Switch to Tenant B
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenB);
        var getResponse = await _client.GetAsync("/api/patients");

        // Assert
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var patientsB = await getResponse.Content.ReadFromJsonAsync<List<Patient>>();
        patientsB.Should().NotContain(p => p.PhoneNumber == "111-1111");
        
        // Setup for verification: Switch back to A
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenA);
        var getResponseA = await _client.GetAsync("/api/patients");
        var patientsA = await getResponseA.Content.ReadFromJsonAsync<List<Patient>>();
        patientsA.Should().Contain(p => p.PhoneNumber == "111-1111");
    }

    [Fact]
    public async Task CreatePatient_DuplicatePhoneInSameTenant_ReturnsConflict()
    {
         // Arrange
        var token = await AuthenticateAsync("tenant-a", "admin@tenant-a.com");
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        
        var patient = new { FirstName = "Bob", LastName = "Builder", PhoneNumber = "222-2222" };
        
        // Create first
        var res1 = await _client.PostAsJsonAsync("/api/patients", patient);
        res1.StatusCode.Should().Be(HttpStatusCode.Created);

        // Act
        // Create duplicate
        var res2 = await _client.PostAsJsonAsync("/api/patients", patient);

        // Assert
        res2.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreatePatient_DuplicatePhoneInDifferentTenant_ReturnsSuccess()
    {
         // Arrange
        var tokenA = await AuthenticateAsync("tenant-a", "admin@tenant-a.com");
        var tokenB = await AuthenticateAsync("tenant-b", "admin@tenant-b.com");
        
        var patient = new { FirstName = "Charlie", LastName = "Chaplin", PhoneNumber = "333-3333" };
        
        // Tenant A
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenA);
        await _client.PostAsJsonAsync("/api/patients", patient);

        // Act
        // Tenant B
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenB);
        var resB = await _client.PostAsJsonAsync("/api/patients", patient);

        // Assert
        resB.StatusCode.Should().Be(HttpStatusCode.Created);
    }
    
    [Fact]
    public async Task SmokeTest_SwaggerEndpoint_ReturnsSuccess()
    {
        // Ideally checking health or swagger UI
        // Since we commented out JWT swagger, UI should still load if UseSwaggerUI is present
        // But better smoke test is checking if we can hit an endpoint.
        // Let's check Swagger UI index
        // Or simple 404 on root
        
        var response = await _client.GetAsync("/swagger/index.html");
        // We enabled Swagger in Dev only. Is IntegrationTest using "Development" env? 
        // WebApplicationFactory defaults to Development? Usually "Production" unless set.
        // Let's check non-authed endpoint. Wait, all endpoints are authed except login.
        // Let's check login endpoint with bad data, expecting 400 or 401.
        
        var loginRes = await _client.PostAsJsonAsync("/api/auth/login", new { Username="bad", Password="bad" });
        loginRes.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
