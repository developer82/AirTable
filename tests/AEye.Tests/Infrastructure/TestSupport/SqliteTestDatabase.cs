using AirTable.Infrastructure.Configuration;
using AirTable.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace AEye.Tests.Infrastructure.TestSupport;

/// <summary>
/// Spins up an isolated, file-based SQLite database in the temp directory for repository tests,
/// wiring up a real connection factory and initializer. Deletes the file on disposal.
/// </summary>
public sealed class SqliteTestDatabase : IDisposable
{
    private readonly string _filePath;

    public SqliteTestDatabase()
    {
        _filePath = Path.Combine(Path.GetTempPath(), $"airtable-test-{Guid.NewGuid():N}.db");
        var options = Options.Create(new PersistenceOptions { ConnectionString = $"Data Source={_filePath}" });

        ConnectionFactory = new SqliteConnectionFactory(options, NullLogger<SqliteConnectionFactory>.Instance);
        Initializer = new DatabaseInitializer(ConnectionFactory, NullLogger<DatabaseInitializer>.Instance);
    }

    public SqliteConnectionFactory ConnectionFactory { get; }

    public DatabaseInitializer Initializer { get; }

    public CellRepository CreateCellRepository()
    {
        return new CellRepository(ConnectionFactory, NullLogger<CellRepository>.Instance);
    }

    public UserRepository CreateUserRepository()
    {
        return new UserRepository(ConnectionFactory, NullLogger<UserRepository>.Instance);
    }

    public void Dispose()
    {
        // Release pooled connections so the underlying file can be deleted.
        SqliteConnection.ClearAllPools();

        try
        {
            if (File.Exists(_filePath))
            {
                File.Delete(_filePath);
            }
        }
        catch (IOException)
        {
            // Best-effort cleanup; a leftover temp file is not fatal to the test run.
        }
    }
}
