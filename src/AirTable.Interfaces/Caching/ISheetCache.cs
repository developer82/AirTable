using AirTable.Domain.Entities;

namespace AirTable.Interfaces.Caching;

/// <summary>
/// Provides the single in-memory <see cref="Sheet"/> instance, loaded through from persistence on first access.
/// </summary>
public interface ISheetCache
{
    /// <summary>Returns the cached sheet, rehydrating it from the repository if not already cached.</summary>
    Task<Sheet> GetSheetAsync(CancellationToken cancellationToken = default);
}
