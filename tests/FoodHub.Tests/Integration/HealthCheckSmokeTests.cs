using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FoodHub.Tests.Integration;

/// <summary>
/// Kiểm thử tích hợp khởi tạo khung (Init): kiểm chứng API khởi động và /healthz trả 200 OK trên CI.
/// </summary>
public class HealthCheckSmokeTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Healthz_ReturnsOk()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/healthz");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
