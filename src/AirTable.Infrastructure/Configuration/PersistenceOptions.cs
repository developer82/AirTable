namespace AirTable.Infrastructure.Configuration;

/// <summary>
/// Options controlling the SQLite persistence layer. Bound from the <c>Persistence</c> configuration section,
/// falling back to the <c>ConnectionStrings:Sqlite</c> value.
/// </summary>
public sealed class PersistenceOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "Persistence";

    /// <summary>The ADO.NET connection string for the SQLite database.</summary>
    public string ConnectionString { get; set; } = "Data Source=airtable.db";
}
