using System.Net;
using System.Net.Http.Json;
using AirTable.API.Contracts.Responses;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AEye.Tests.Endpoints.Health;

/// <summary>
/// Integration tests for the health-check endpoint, exercised through the real request pipeline.
/// </summary>
public sealed class HealthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public HealthEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetHealth_ReturnsOk()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetHealth_ReturnsHealthyStatus()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var body = await client.GetFromJsonAsync<HealthResponse>("/health");

        // Assert
        body.Should().NotBeNull();
        body!.Status.Should().Be("Healthy");
        body.Timestamp.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task UnknownRoute_ReturnsNotFound()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/does-not-exist");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
