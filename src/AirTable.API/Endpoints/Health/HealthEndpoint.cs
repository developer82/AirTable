using AirTable.API.Contracts.Responses;
using FastEndpoints;
using Microsoft.Extensions.Logging;

namespace AirTable.API.Endpoints.Health;

/// <summary>
/// Health-check endpoint. Returns service status; used by probes and to verify the API is wired correctly.
/// </summary>
public sealed class HealthEndpoint : EndpointWithoutRequest<HealthResponse>
{
    private readonly ILogger<HealthEndpoint> _logger;

    public HealthEndpoint(ILogger<HealthEndpoint> logger)
    {
        _logger = logger;
    }

    public override void Configure()
    {
        Get("/health");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        try
        {
            _logger.LogInformation("Health check requested.");

            var response = new HealthResponse
            {
                Status = "Healthy",
                Timestamp = DateTime.UtcNow
            };

            await Send.OkAsync(response, cancellation: ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed.");
            throw;
        }
    }
}
