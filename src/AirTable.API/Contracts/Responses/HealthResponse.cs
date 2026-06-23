namespace AirTable.API.Contracts.Responses;

/// <summary>
/// Response returned by the health-check endpoint.
/// </summary>
public sealed class HealthResponse
{
    /// <summary>Current service status.</summary>
    public string Status { get; init; } = "Healthy";

    /// <summary>UTC timestamp the health check was evaluated.</summary>
    public DateTime Timestamp { get; init; }
}
