using AEye.Tests.Infrastructure.TestSupport;
using AirTable.Domain.Entities;
using AirTable.Domain.Enums;
using FluentAssertions;

namespace AEye.Tests.Infrastructure.Persistence;

/// <summary>Integration tests for <see cref="AirTable.Infrastructure.Persistence.CellRepository"/> against SQLite.</summary>
public sealed class CellRepositoryTests
{
    [Fact]
    public async Task UpsertAsync_ThenGetAll_ReturnsPersistedCell()
    {
        using var db = new SqliteTestDatabase();
        await db.Initializer.InitializeAsync();
        var repository = db.CreateCellRepository();

        await repository.UpsertAsync(new Cell("A1", "5", CellType.Value));

        var cells = await repository.GetAllAsync();

        cells.Should().ContainSingle();
        cells[0].Address.Should().Be("A1");
        cells[0].RawValue.Should().Be("5");
        cells[0].Type.Should().Be(CellType.Value);
    }

    [Fact]
    public async Task UpsertAsync_ExistingAddress_OverwritesValue()
    {
        using var db = new SqliteTestDatabase();
        await db.Initializer.InitializeAsync();
        var repository = db.CreateCellRepository();

        await repository.UpsertAsync(new Cell("A1", "5", CellType.Value));
        await repository.UpsertAsync(new Cell("A1", "B1+1", CellType.Formula));

        var cells = await repository.GetAllAsync();

        cells.Should().ContainSingle();
        cells[0].RawValue.Should().Be("B1+1");
        cells[0].Type.Should().Be(CellType.Formula);
    }

    [Fact]
    public async Task GetAllAsync_EmptyDatabase_ReturnsEmpty()
    {
        using var db = new SqliteTestDatabase();
        await db.Initializer.InitializeAsync();
        var repository = db.CreateCellRepository();

        var cells = await repository.GetAllAsync();

        cells.Should().BeEmpty();
    }
}
