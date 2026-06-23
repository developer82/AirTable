using AirTable.Domain.Entities;

namespace AirTable.Interfaces.Persistence;

/// <summary>
/// Persistence for spreadsheet cells.
/// </summary>
public interface ICellRepository
{
    /// <summary>Returns all persisted cells, used to rehydrate the in-memory sheet.</summary>
    Task<IReadOnlyList<Cell>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Inserts or updates a single cell by its address.</summary>
    Task UpsertAsync(Cell cell, CancellationToken cancellationToken = default);
}
