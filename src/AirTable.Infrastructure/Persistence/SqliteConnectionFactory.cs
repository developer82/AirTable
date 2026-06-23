using System.Data.Common;
using AirTable.Infrastructure.Configuration;
using AirTable.Interfaces.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AirTable.Infrastructure.Persistence;

/// <summary>
/// Creates and opens SQLite connections using the configured connection string.
/// </summary>
public sealed class SqliteConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;
    private readonly ILogger<SqliteConnectionFactory> _logger;

    public SqliteConnectionFactory(IOptions<PersistenceOptions> options, ILogger<SqliteConnectionFactory> logger)
    {
        _connectionString = options.Value.ConnectionString;
        _logger = logger;
    }

    public async Task<DbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new SqliteConnection(_connectionString);
        try
        {
            await connection.OpenAsync(cancellationToken);
            return connection;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to open SQLite connection.");
            await connection.DisposeAsync();
            throw;
        }
    }
}
