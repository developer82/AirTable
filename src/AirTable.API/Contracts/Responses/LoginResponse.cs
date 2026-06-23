namespace AirTable.API.Contracts.Responses;

/// <summary>Returned on successful login.</summary>
public sealed class LoginResponse
{
    /// <summary>The signed JWT bearer token to present on subsequent requests.</summary>
    public string Token { get; set; } = string.Empty;
}
