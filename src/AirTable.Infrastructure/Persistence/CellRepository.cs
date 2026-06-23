using AirTable.Domain.Entities;
using AirTable.Domain.Enums;
using AirTable.Interfaces.Persistence;
using Dapper;
using Microsoft.Extensions.Logging;

namespace AirTable.Infrastructure.Persistence;

/// <summary>
/// Dapper-backed persistence for spreadsheet cells.
/// </summary>
public sealed class CellRepository : ICellRepository
{
    private const string SelectAll = """
        SELECT Address, RawValue, CellType
        FROM Cells;
        """;

    private const string UpsertCell = """
        INSERT INTO Cells (Address, RawValue, CellType)
        VALUES (@Address, @RawValue, @CellType)
        ON CONFLICT(Address) DO UPDATE SET
            RawValue = excluded.RawValue,
            CellType = excluded.CellType;
        """;

    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ILogger<CellRepository> _logger;

    public CellRepository(IDbConnectionFactory connectionFactory, ILogger<CellRepository> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Cell>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

            var rows = await connection.QueryAsync<CellRow>(SelectAll);

            return rows
                .Select(row => new Cell(row.Address, row.RawValue, (CellType)(int)row.CellType))
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load cells.");
            throw;
        }
    }

    public async Task UpsertAsync(Cell cell, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

            await connection.ExecuteAsync(UpsertCell, new
            {
                cell.Address,
                cell.RawValue,
                CellType = (int)cell.Type
            });

            _logger.LogInformation("Persisted cell '{Address}'.", cell.Address);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to persist cell '{Address}'.", cell.Address);
            throw;
        }
    }

    private sealed record CellRow(string Address, string RawValue, long CellType);
}
