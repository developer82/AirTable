using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace AEye.Tests.Endpoints.TestSupport;

/// <summary>
/// A <see cref="WebApplicationFactory{TEntryPoint}"/> that runs the API against an isolated temp SQLite
/// database and a deterministic signing key, so endpoint tests are self-contained and repeatable.
/// </summary>
public sealed class AirTableApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath =
        Path.Combine(Path.GetTempPath(), $"airtable-api-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Sqlite", $"Data Source={_databasePath}");
        builder.UseSetting($"Auth:JwtSigningKey", "integration-test-signing-key-0123456789-abcdefghij");
        builder.UseSetting("Auth:ExpiryMinutes", "60");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing)
        {
            return;
        }

        // Release pooled connections so the temp database file can be removed.
        SqliteConnection.ClearAllPools();

        try
        {
            if (File.Exists(_databasePath))
            {
                File.Delete(_databasePath);
            }
        }
        catch (IOException)
        {
            // Best-effort cleanup.
        }
    }
}
