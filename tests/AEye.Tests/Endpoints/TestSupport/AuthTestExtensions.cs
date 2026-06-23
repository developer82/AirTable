using System.Net.Http.Headers;
using System.Net.Http.Json;
using AirTable.API.Contracts.Responses;

namespace AEye.Tests.Endpoints.TestSupport;

/// <summary>Helpers for acquiring and attaching bearer tokens in endpoint tests.</summary>
public static class AuthTestExtensions
{
    /// <summary>Logs in with the supplied credentials and returns the issued token.</summary>
    public static async Task<string> LoginAndGetTokenAsync(
        this HttpClient client,
        string username = "Ophir",
        string password = "123456")
    {
        var response = await client.PostAsJsonAsync("/login", new { username, password });
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return body!.Token;
    }

    /// <summary>Logs in and returns a client with the bearer token attached to all requests.</summary>
    public static async Task<HttpClient> CreateAuthenticatedClientAsync(this AirTableApiFactory factory)
    {
        var client = factory.CreateClient();
        var token = await client.LoginAndGetTokenAsync();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }
}
