using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FoodHub.Tests.Integration;

public sealed class HealthCheckApiFactory : WebApplicationFactory<Program>
{
    private const string TestJwtSecret = "FoodHub-Dev-Only-Jwt-Signing-Key-Change-In-Production-2026!";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("Jwt:SecretKey", TestJwtSecret);

        var testConnection = Environment.GetEnvironmentVariable("FOODHUB_TEST_CONNECTION");
        if (!string.IsNullOrWhiteSpace(testConnection))
            builder.UseSetting("ConnectionStrings:FoodHub", testConnection);
    }
}

public class HealthCheckSmokeTests(HealthCheckApiFactory factory) : IClassFixture<HealthCheckApiFactory>
{
    [Fact]
    public async Task Healthz_ReturnsOk()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/healthz");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
