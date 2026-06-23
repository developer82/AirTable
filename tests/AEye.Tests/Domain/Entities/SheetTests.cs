using AirTable.Domain.Entities;
using AirTable.Domain.Exceptions;
using FluentAssertions;

namespace AEye.Tests.Domain.Entities;

/// <summary>Unit tests for the <see cref="Sheet"/> aggregate: value/ref/formula evaluation, dependency
/// tracking, and circular-reference detection.</summary>
public sealed class SheetTests
{
    [Fact]
    public void GetValue_ValueCell_ReturnsNumber()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "5");

        sheet.GetValue("A1").Should().Be(5m);
    }

    [Fact]
    public void GetValue_DecimalValue_ReturnsDecimal()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "5.7");

        sheet.GetValue("A1").Should().Be(5.7m);
    }

    [Fact]
    public void GetValue_RefCell_ResolvesTarget()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "5");
        sheet.SetCell("B1", "A1");

        sheet.GetValue("B1").Should().Be(5m);
    }

    [Fact]
    public void GetValue_ChainedRefs_ResolveTransitively()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "9");
        sheet.SetCell("B1", "A1");
        sheet.SetCell("C1", "B1");

        sheet.GetValue("C1").Should().Be(9m);
    }

    [Fact]
    public void GetValue_FormulaWithNumbersOnly_ReturnsSum()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "2+5+88");

        sheet.GetValue("A1").Should().Be(95m);
    }

    [Fact]
    public void GetValue_FormulaWithRefsAndNumbers_ReturnsSum()
    {
        // Mirrors the requirements example: A1=5, B1=A1 -> 5, C1=A1+B1 -> 10.
        var sheet = new Sheet();
        sheet.SetCell("A1", "5");
        sheet.SetCell("B1", "A1");
        sheet.SetCell("C1", "A1+B1");

        sheet.GetValue("C1").Should().Be(10m);
    }

    [Fact]
    public void GetValue_FormulaReferencingFormulas_EvaluatesRecursively()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "5");
        sheet.SetCell("B1", "A1");
        sheet.SetCell("C1", "A1+B1");
        sheet.SetCell("D1", "C1+3");

        sheet.GetValue("D1").Should().Be(13m);
    }

    [Fact]
    public void GetValue_SameCellReachedViaMultiplePaths_DoesNotThrow()
    {
        // B1 references A1, and C1 references both A1 and B1; A1 is legitimately reached twice.
        var sheet = new Sheet();
        sheet.SetCell("A1", "5");
        sheet.SetCell("B1", "A1");
        sheet.SetCell("C1", "A1+B1");

        var act = () => sheet.GetValue("C1");

        act.Should().NotThrow();
    }

    [Fact]
    public void GetValue_MissingCell_ReturnsZero()
    {
        var sheet = new Sheet();

        sheet.GetValue("Z99").Should().Be(0m);
    }

    [Fact]
    public void GetValue_FormulaWithMissingReference_TreatsItAsZero()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "10");
        sheet.SetCell("B1", "A1+C1");

        sheet.GetValue("B1").Should().Be(10m);
    }

    [Fact]
    public void GetValue_DirectCircularReference_Throws()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "A1");

        var act = () => sheet.GetValue("A1");

        act.Should().Throw<CircularReferenceException>();
    }

    [Fact]
    public void GetValue_IndirectCircularReference_Throws()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "B1");
        sheet.SetCell("B1", "A1");

        var act = () => sheet.GetValue("A1");

        act.Should().Throw<CircularReferenceException>();
    }

    [Fact]
    public void GetValue_CircularReferenceThroughFormula_Throws()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "B1+1");
        sheet.SetCell("B1", "A1+1");

        var act = () => sheet.GetValue("A1");

        act.Should().Throw<CircularReferenceException>();
    }

    [Fact]
    public void SetCell_InvalidValue_ThrowsInvalidFormat()
    {
        var sheet = new Sheet();

        var act = () => sheet.SetCell("A1", "A1-B1");

        act.Should().Throw<InvalidCellFormatException>();
    }

    [Fact]
    public void SetCell_InvalidAddress_ThrowsInvalidAddress()
    {
        var sheet = new Sheet();

        var act = () => sheet.SetCell("1A", "5");

        act.Should().Throw<InvalidCellAddressException>();
    }

    [Fact]
    public void SetCell_UpdatesExistingCell()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "5");
        sheet.SetCell("A1", "10");

        sheet.GetValue("A1").Should().Be(10m);
    }

    [Fact]
    public void GetReferencingCells_TracksDependents()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "5");
        sheet.SetCell("B1", "A1");
        sheet.SetCell("C1", "A1+B1");

        sheet.GetReferencingCells("A1").Should().BeEquivalentTo("B1", "C1");
    }

    [Fact]
    public void GetReferencingCells_AfterUpdate_DropsStaleDependents()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "5");
        sheet.SetCell("B1", "A1");

        // B1 no longer references A1.
        sheet.SetCell("B1", "99");

        sheet.GetReferencingCells("A1").Should().BeEmpty();
    }

    [Fact]
    public void GetSnapshot_ReturnsSetCellsWithComputedValues()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "5");
        sheet.SetCell("B1", "A1");
        sheet.SetCell("C1", "A1+B1");

        var snapshot = sheet.GetSnapshot();

        snapshot.Should().HaveCount(3);
        snapshot.Single(cell => cell.Address == "C1").ComputedValue.Should().Be(10m);
    }

    [Fact]
    public void GetSnapshot_CircularCell_ReportsErrorAndNullValue()
    {
        var sheet = new Sheet();
        sheet.SetCell("A1", "B1");
        sheet.SetCell("B1", "A1");

        var snapshot = sheet.GetSnapshot();

        snapshot.Should().OnlyContain(cell => cell.ComputedValue == null && cell.Error != null);
    }

    [Fact]
    public void GetSnapshot_ExcludesPlaceholderCells()
    {
        var sheet = new Sheet();
        // References D9 which is never explicitly set; it becomes an empty placeholder.
        sheet.SetCell("A1", "D9");

        var snapshot = sheet.GetSnapshot();

        snapshot.Should().ContainSingle(cell => cell.Address == "A1");
        snapshot.Should().NotContain(cell => cell.Address == "D9");
    }
}
