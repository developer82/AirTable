namespace AirTable.Infrastructure.Configuration;

/// <summary>
/// Options controlling JWT bearer token issuance and validation. Bound from the <c>Auth</c> configuration section.
/// </summary>
public sealed class JwtOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "Auth";

    /// <summary>The symmetric signing key used to sign and validate tokens. Must be supplied via configuration.</summary>
    public string JwtSigningKey { get; set; } = string.Empty;

    /// <summary>Token lifetime in minutes.</summary>
    public int ExpiryMinutes { get; set; } = 480;
}
