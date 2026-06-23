using AirTable.Domain.Entities;
using AirTable.Interfaces.Caching;
using AirTable.Interfaces.Persistence;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace AirTable.Infrastructure.Caching;

/// <summary>
/// Holds the single in-memory <see cref="Sheet"/> instance, rehydrated from persistence on first access
/// and cached for the application lifetime. Writes mutate this same instance so subsequent reads are served
/// entirely from memory.
/// </summary>
public sealed class SheetCache : ISheetCache, IDisposable
{
    private const string CacheKey = "airtable:sheet";

    private readonly IMemoryCache _cache;
    private readonly ICellRepository _cellRepository;
    private readonly ILogger<SheetCache> _logger;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    public SheetCache(IMemoryCache cache, ICellRepository cellRepository, ILogger<SheetCache> logger)
    {
        _cache = cache;
        _cellRepository = cellRepository;
        _logger = logger;
    }

    public async Task<Sheet> GetSheetAsync(CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(CacheKey, out Sheet? cached) && cached is not null)
        {
            return cached;
        }

        await _initLock.WaitAsync(cancellationToken);
        try
        {
            // Double-checked: another caller may have populated the cache while we waited.
            if (_cache.TryGetValue(CacheKey, out cached) && cached is not null)
            {
                return cached;
            }

            var sheet = await LoadSheetAsync(cancellationToken);
            _cache.Set(CacheKey, sheet);
            return sheet;
        }
        finally
        {
            _initLock.Release();
        }
    }

    private async Task<Sheet> LoadSheetAsync(CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Loading sheet from persistence into cache.");

            var sheet = new Sheet();
            var cells = await _cellRepository.GetAllAsync(cancellationToken);

            foreach (var cell in cells)
            {
                // Re-applying raw values rebuilds cell typing and reverse-reference links.
                sheet.SetCell(cell.Address, cell.RawValue);
            }

            _logger.LogInformation("Loaded {Count} cell(s) into the cached sheet.", cells.Count);
            return sheet;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load sheet into cache.");
            throw;
        }
    }

    public void Dispose()
    {
        _initLock.Dispose();
    }
}
