using System.Data.Common;

namespace AirTable.Interfaces.Persistence;

/// <summary>
/// Creates open database connections. Abstracts the concrete provider (SQLite) from consumers.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>Creates and opens a new database connection.</summary>
    Task<DbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default);
}
