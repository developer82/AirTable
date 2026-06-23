using AirTable.Infrastructure.Configuration;
using FastEndpoints;
using FastEndpoints.Security;
using FastEndpoints.Swagger;

namespace AirTable.API;

/// <summary>
/// Registers API-layer services (FastEndpoints, JWT authentication, Swagger) into the DI container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds API-layer services: JWT bearer authentication/authorization, FastEndpoints, and Swagger.
    /// </summary>
    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
    {
        var signingKey = configuration.GetSection(JwtOptions.SectionName)[nameof(JwtOptions.JwtSigningKey)];

        if (string.IsNullOrWhiteSpace(signingKey))
        {
            throw new InvalidOperationException(
                $"Configuration value '{JwtOptions.SectionName}:{nameof(JwtOptions.JwtSigningKey)}' is required.");
        }

        services
            .AddAuthenticationJwtBearer(options => options.SigningKey = signingKey)
            .AddAuthorization();

        services
            .AddFastEndpoints()
            .SwaggerDocument();

        return services;
    }
}
