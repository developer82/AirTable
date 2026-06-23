using AirTable.Domain.Enums;
using AirTable.Domain.Exceptions;
using AirTable.Domain.Formulas;
using FluentAssertions;

namespace AEye.Tests.Domain.Formulas;

/// <summary>Unit tests for <see cref="FormulaParser"/> classification, tokenization, and reference extraction.</summary>
public sealed class FormulaParserTests
{
    [Theory]
    [InlineData("", CellType.Empty)]
    [InlineData("   ", CellType.Empty)]
    [InlineData("5", CellType.Value)]
    [InlineData("5.7", CellType.Value)]
    [InlineData("-2", CellType.Value)]
    [InlineData("400", CellType.Value)]
    [InlineData("B3", CellType.Ref)]
    [InlineData("f9", CellType.Ref)]
    [InlineData("A3+B6+88", CellType.Formula)]
    [InlineData("1+2+3", CellType.Formula)]
    [InlineData("A1 + B1", CellType.Formula)]
    public void Classify_ReturnsExpectedType(string raw, CellType expected)
    {
        FormulaParser.Classify(raw).Should().Be(expected);
    }

    [Theory]
    [InlineData("A1-B1")]
    [InlineData("A1*B1")]
    [InlineData("hello")]
    [InlineData("A1+")]
    [InlineData("+A1")]
    [InlineData("A1+#")]
    public void Classify_InvalidValue_Throws(string raw)
    {
        var act = () => FormulaParser.Classify(raw);

        act.Should().Throw<InvalidCellFormatException>();
    }

    [Fact]
    public void Tokenize_SplitsAndTrimsOperands()
    {
        var tokens = FormulaParser.Tokenize("A1 + 2 + B3");

        tokens.Should().Equal("A1", "2", "B3");
    }

    [Fact]
    public void ExtractReferences_Formula_ReturnsOnlyNormalizedAddresses()
    {
        var references = FormulaParser.ExtractReferences("a1+2+b3", CellType.Formula);

        references.Should().Equal("A1", "B3");
    }

    [Fact]
    public void ExtractReferences_Ref_ReturnsSingleNormalizedAddress()
    {
        var references = FormulaParser.ExtractReferences("b3", CellType.Ref);

        references.Should().Equal("B3");
    }

    [Theory]
    [InlineData(CellType.Value)]
    [InlineData(CellType.Empty)]
    public void ExtractReferences_NonReferencingTypes_ReturnEmpty(CellType type)
    {
        FormulaParser.ExtractReferences("5", type).Should().BeEmpty();
    }

    [Fact]
    public void ParseNumber_InvalidToken_Throws()
    {
        var act = () => FormulaParser.ParseNumber("abc");

        act.Should().Throw<InvalidCellFormatException>();
    }
}
