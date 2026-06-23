using AirTable.Domain.ValueObjects;

namespace AirTable.Interfaces.Services;

/// <summary>
/// Application-facing operations over the spreadsheet: reading computed cell values, setting cells,
/// and retrieving the full sheet state. Backed by the in-memory cache and persisted storage.
/// </summary>
public interface ISheetService
{
    /// <summary>Computes and returns the value of a cell.</summary>
    Task<decimal> GetCellValueAsync(string address, CancellationToken cancellationToken = default);

    /// <summary>Sets a cell's raw value and persists the change.</summary>
    Task SetCellAsync(string address, string? rawValue, CancellationToken cancellationToken = default);

    /// <summary>Returns a snapshot of every set cell with its computed value.</summary>
    Task<IReadOnlyList<CellSnapshot>> GetSheetAsync(CancellationToken cancellationToken = default);
}
