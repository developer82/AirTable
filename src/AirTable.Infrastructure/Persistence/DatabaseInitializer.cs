using AirTable.Interfaces.Persistence;
using Dapper;
using Microsoft.Extensions.Logging;

namespace AirTable.Infrastructure.Persistence;

/// <summary>
/// Creates the database schema if it does not yet exist and seeds the initial sample user.
/// </summary>
public sealed class DatabaseInitializer : IDatabaseInitializer
{
    private const string CreateUsersTable = """
        CREATE TABLE IF NOT EXISTS Users (
            Id       INTEGER PRIMARY KEY AUTOINCREMENT,
            Name     TEXT NOT NULL,
            Username TEXT NOT NULL UNIQUE,
            Password TEXT NOT NULL
        );
        """;

    private const string CreateCellsTable = """
        CREATE TABLE IF NOT EXISTS Cells (
            Address  TEXT PRIMARY KEY,
            RawValue TEXT NOT NULL,
            CellType INTEGER NOT NULL
        );
        """;

    // Seeds the sample user only when no user with that username already exists.
    private const string SeedUser = """
        INSERT INTO Users (Name, Username, Password)
        SELECT @Name, @Username, @Password
        WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = @Username);
        """;

    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(IDbConnectionFactory connectionFactory, ILogger<DatabaseInitializer> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Initializing database schema and seed data.");

            await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

            await connection.ExecuteAsync(CreateUsersTable);
            await connection.ExecuteAsync(CreateCellsTable);

            var seeded = await connection.ExecuteAsync(SeedUser, new
            {
                Name = "Ophir",
                Username = "Ophir",
                Password = "123456"
            });

            if (seeded > 0)
            {
                _logger.LogInformation("Seeded sample user 'Ophir'.");
            }

            _logger.LogInformation("Database initialization complete.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database initialization failed.");
            throw;
        }
    }
}
