using AirTable.Application.Services;
using AirTable.Domain.Entities;
using AirTable.Domain.Exceptions;
using AirTable.Interfaces.Caching;
using AirTable.Interfaces.Persistence;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace AEye.Tests.Application.Services;

/// <summary>Unit tests for <see cref="SheetService"/> coordination of cache reads and persistence.</summary>
public sealed class SheetServiceTests
{
    private readonly Mock<ISheetCache> _sheetCache = new();
    private readonly Mock<ICellRepository> _cellRepository = new();
    private readonly Sheet _sheet = new();

    public SheetServiceTests()
    {
        _sheetCache
            .Setup(cache => cache.GetSheetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_sheet);
    }

    private SheetService CreateService()
    {
        return new SheetService(_sheetCache.Object, _cellRepository.Object, NullLogger<SheetService>.Instance);
    }

    [Fact]
    public async Task GetCellValueAsync_ReturnsComputedValue()
    {
        _sheet.SetCell("A1", "5");
        _sheet.SetCell("B1", "A1+5");

        var value = await CreateService().GetCellValueAsync("B1");

        value.Should().Be(10m);
    }

    [Fact]
    public async Task SetCellAsync_MutatesSheetAndPersistsCell()
    {
        await CreateService().SetCellAsync("A1", "5");

        _sheet.GetValue("A1").Should().Be(5m);
        _cellRepository.Verify(
            repo => repo.UpsertAsync(
                It.Is<Cell>(cell => cell.Address == "A1" && cell.RawValue == "5"),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task SetCellAsync_InvalidValue_DoesNotPersist()
    {
        var act = async () => await CreateService().SetCellAsync("A1", "A1-B1");

        await act.Should().ThrowAsync<InvalidCellFormatException>();
        _cellRepository.Verify(
            repo => repo.UpsertAsync(It.IsAny<Cell>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetSheetAsync_ReturnsSnapshot()
    {
        _sheet.SetCell("A1", "5");
        _sheet.SetCell("B1", "A1");

        var snapshot = await CreateService().GetSheetAsync();

        snapshot.Should().HaveCount(2);
    }
}
