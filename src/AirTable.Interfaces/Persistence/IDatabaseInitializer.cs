namespace AirTable.Interfaces.Persistence;

/// <summary>
/// Ensures the database schema exists and seed data is present. Invoked once at application startup.
/// </summary>
public interface IDatabaseInitializer
{
    /// <summary>Creates tables if missing and seeds initial data.</summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
