using AirTable.Infrastructure.Caching;
using AirTable.Infrastructure.Configuration;
using AirTable.Infrastructure.Persistence;
using AirTable.Infrastructure.Security;
using AirTable.Interfaces.Caching;
using AirTable.Interfaces.Persistence;
using AirTable.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AirTable.Infrastructure;

/// <summary>
/// Registers Infrastructure-layer services (persistence, cache, 3rd-party clients) into the DI container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds Infrastructure-layer services: SQLite persistence, in-memory sheet cache, and token issuance.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<PersistenceOptions>()
            .Configure(options =>
            {
                configuration.GetSection(PersistenceOptions.SectionName).Bind(options);
                var connectionString = configuration.GetConnectionString("Sqlite");
                if (!string.IsNullOrWhiteSpace(connectionString))
                {
                    options.ConnectionString = connectionString;
                }
            });

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName));

        services.AddMemoryCache();

        // Stateless, connection-per-operation components are safe to share as singletons.
        services.AddSingleton<IDbConnectionFactory, SqliteConnectionFactory>();
        services.AddSingleton<IDatabaseInitializer, DatabaseInitializer>();
        services.AddSingleton<IUserRepository, UserRepository>();
        services.AddSingleton<ICellRepository, CellRepository>();
        services.AddSingleton<ISheetCache, SheetCache>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        return services;
    }
}
