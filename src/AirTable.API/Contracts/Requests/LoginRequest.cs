namespace AirTable.API.Contracts.Requests;

/// <summary>Credentials supplied to the login endpoint.</summary>
public sealed class LoginRequest
{
    /// <summary>The user's login name.</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>The user's password.</summary>
    public string Password { get; set; } = string.Empty;
}
