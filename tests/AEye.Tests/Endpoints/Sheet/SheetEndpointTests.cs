using System.Net;
using System.Net.Http.Json;
using AEye.Tests.Endpoints.TestSupport;
using AirTable.API.Contracts.Responses;
using FluentAssertions;

namespace AEye.Tests.Endpoints.Sheet;

/// <summary>Integration tests for the full-sheet-state endpoint.</summary>
public sealed class SheetEndpointTests
{
    [Fact]
    public async Task GetSheet_WithoutToken_ReturnsUnauthorized()
    {
        using var factory = new AirTableApiFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/sheet");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetSheet_ReturnsAllSetCellsWithComputedValues()
    {
        using var factory = new AirTableApiFactory();
        var client = await factory.CreateAuthenticatedClientAsync();

        await client.PostAsJsonAsync("/cells/A1", new { value = "5" });
        await client.PostAsJsonAsync("/cells/B1", new { value = "A1" });
        await client.PostAsJsonAsync("/cells/C1", new { value = "A1+B1" });

        var body = await client.GetFromJsonAsync<SheetResponse>("/sheet");

        body!.Cells.Should().HaveCount(3);
        body.Cells.Single(cell => cell.Address == "C1").Value.Should().Be(10m);
        body.Cells.Single(cell => cell.Address == "B1").Type.Should().Be("Ref");
    }
}
