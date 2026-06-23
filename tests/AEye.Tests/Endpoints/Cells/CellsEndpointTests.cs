using System.Net;
using System.Net.Http.Json;
using AEye.Tests.Endpoints.TestSupport;
using AirTable.API.Contracts.Responses;
using FluentAssertions;

namespace AEye.Tests.Endpoints.Cells;

/// <summary>Integration tests for the cell get/set endpoints, including auth and error handling.</summary>
public sealed class CellsEndpointTests
{
    [Fact]
    public async Task GetCell_WithoutToken_ReturnsUnauthorized()
    {
        using var factory = new AirTableApiFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/cells/A1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task SetCell_WithoutToken_ReturnsUnauthorized()
    {
        using var factory = new AirTableApiFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/cells/A1", new { value = "5" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task SetThenGet_Value_ReturnsComputedValue()
    {
        using var factory = new AirTableApiFactory();
        var client = await factory.CreateAuthenticatedClientAsync();

        var setResponse = await client.PostAsJsonAsync("/cells/A1", new { value = "5" });
        setResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var body = await client.GetFromJsonAsync<CellValueResponse>("/cells/A1");

        body!.Address.Should().Be("A1");
        body.Value.Should().Be(5m);
    }

    [Fact]
    public async Task SetThenGet_Formula_ReturnsComputedValue()
    {
        using var factory = new AirTableApiFactory();
        var client = await factory.CreateAuthenticatedClientAsync();

        await client.PostAsJsonAsync("/cells/A1", new { value = "5" });
        await client.PostAsJsonAsync("/cells/B1", new { value = "A1" });
        await client.PostAsJsonAsync("/cells/C1", new { value = "A1+B1" });

        var body = await client.GetFromJsonAsync<CellValueResponse>("/cells/C1");

        body!.Value.Should().Be(10m);
    }

    [Fact]
    public async Task SetCell_InvalidAddress_ReturnsBadRequest()
    {
        using var factory = new AirTableApiFactory();
        var client = await factory.CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/cells/1A", new { value = "5" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task SetCell_InvalidValue_ReturnsBadRequest()
    {
        using var factory = new AirTableApiFactory();
        var client = await factory.CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/cells/A1", new { value = "A1-B1" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetCell_InvalidAddress_ReturnsBadRequest()
    {
        using var factory = new AirTableApiFactory();
        var client = await factory.CreateAuthenticatedClientAsync();

        var response = await client.GetAsync("/cells/1A");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetCell_CircularReference_ReturnsConflict()
    {
        using var factory = new AirTableApiFactory();
        var client = await factory.CreateAuthenticatedClientAsync();

        await client.PostAsJsonAsync("/cells/A1", new { value = "B1" });
        await client.PostAsJsonAsync("/cells/B1", new { value = "A1" });

        var response = await client.GetAsync("/cells/A1");

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task GetCell_UnsetCell_ReturnsZero()
    {
        using var factory = new AirTableApiFactory();
        var client = await factory.CreateAuthenticatedClientAsync();

        var body = await client.GetFromJsonAsync<CellValueResponse>("/cells/Z99");

        body!.Value.Should().Be(0m);
    }
}
