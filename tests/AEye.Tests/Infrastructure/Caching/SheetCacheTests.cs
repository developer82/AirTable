using AirTable.Domain.Entities;
using AirTable.Domain.Enums;
using AirTable.Infrastructure.Caching;
using AirTable.Interfaces.Persistence;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace AEye.Tests.Infrastructure.Caching;

/// <summary>Unit tests for <see cref="SheetCache"/> load-through and caching behavior.</summary>
public sealed class SheetCacheTests
{
    private readonly Mock<ICellRepository> _cellRepository = new();
    private readonly MemoryCache _memoryCache = new(new MemoryCacheOptions());

    private SheetCache CreateCache()
    {
        return new SheetCache(_memoryCache, _cellRepository.Object, NullLogger<SheetCache>.Instance);
    }

    [Fact]
    public async Task GetSheetAsync_LoadsCellsFromRepository()
    {
        _cellRepository
            .Setup(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Cell>
            {
                new("A1", "5", CellType.Value),
                new("B1", "A1", CellType.Ref)
            });

        var sheet = await CreateCache().GetSheetAsync();

        sheet.GetValue("B1").Should().Be(5m);
    }

    [Fact]
    public async Task GetSheetAsync_CalledTwice_LoadsOnceAndReturnsSameInstance()
    {
        _cellRepository
            .Setup(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Cell>());

        var cache = CreateCache();
        var first = await cache.GetSheetAsync();
        var second = await cache.GetSheetAsync();

        first.Should().BeSameAs(second);
        _cellRepository.Verify(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
