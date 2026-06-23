using System.Net;
using System.Net.Http.Json;
using AEye.Tests.Endpoints.TestSupport;
using AirTable.API.Contracts.Responses;
using FluentAssertions;

namespace AEye.Tests.Endpoints.Auth;

/// <summary>Integration tests for the login endpoint.</summary>
public sealed class LoginEndpointTests
{
    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        using var factory = new AirTableApiFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/login", new { username = "Ophir", password = "123456" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        body!.Token.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Login_InvalidPassword_ReturnsUnauthorized()
    {
        using var factory = new AirTableApiFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/login", new { username = "Ophir", password = "wrong" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_UnknownUser_ReturnsUnauthorized()
    {
        using var factory = new AirTableApiFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/login", new { username = "ghost", password = "123456" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_MissingFields_ReturnsBadRequest()
    {
        using var factory = new AirTableApiFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/login", new { username = "", password = "" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
