using AirTable.Domain.Formulas;
using AirTable.Domain.ValueObjects;
using AirTable.Interfaces.Caching;
using AirTable.Interfaces.Persistence;
using AirTable.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace AirTable.Application.Services;

/// <summary>
/// Coordinates spreadsheet operations: it reads from and mutates the cached in-memory sheet, and persists
/// individual cell changes to the repository so they survive restarts.
/// </summary>
public sealed class SheetService : ISheetService
{
    private readonly ISheetCache _sheetCache;
    private readonly ICellRepository _cellRepository;
    private readonly ILogger<SheetService> _logger;

    public SheetService(ISheetCache sheetCache, ICellRepository cellRepository, ILogger<SheetService> logger)
    {
        _sheetCache = sheetCache;
        _cellRepository = cellRepository;
        _logger = logger;
    }

    public async Task<decimal> GetCellValueAsync(string address, CancellationToken cancellationToken = default)
    {
        try
        {
            var sheet = await _sheetCache.GetSheetAsync(cancellationToken);
            var value = sheet.GetValue(address);

            _logger.LogInformation("Computed value {Value} for cell '{Address}'.", value, address);
            return value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get value for cell '{Address}'.", address);
            throw;
        }
    }

    public async Task SetCellAsync(string address, string? rawValue, CancellationToken cancellationToken = default)
    {
        try
        {
            var sheet = await _sheetCache.GetSheetAsync(cancellationToken);

            // Mutate the cached sheet first so its validation/classification runs before we persist.
            sheet.SetCell(address, rawValue);

            var normalized = CellAddress.Normalize(address);
            var raw = (rawValue ?? string.Empty).Trim();
            var type = FormulaParser.Classify(raw);

            await _cellRepository.UpsertAsync(new Domain.Entities.Cell(normalized, raw, type), cancellationToken);

            _logger.LogInformation("Set cell '{Address}' to '{RawValue}'.", normalized, raw);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to set cell '{Address}'.", address);
            throw;
        }
    }

    public async Task<IReadOnlyList<CellSnapshot>> GetSheetAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var sheet = await _sheetCache.GetSheetAsync(cancellationToken);
            var snapshot = sheet.GetSnapshot();

            _logger.LogInformation("Retrieved sheet snapshot with {Count} cell(s).", snapshot.Count);
            return snapshot;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve sheet snapshot.");
            throw;
        }
    }
}
