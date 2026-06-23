using AirTable.Domain.Exceptions;
using AirTable.Domain.ValueObjects;
using FluentAssertions;

namespace AEye.Tests.Domain.ValueObjects;

/// <summary>Unit tests for <see cref="CellAddress"/> parsing, validation, and normalization.</summary>
public sealed class CellAddressTests
{
    [Theory]
    [InlineData("A1", "A1")]
    [InlineData("b3", "B3")]
    [InlineData("aa100", "AA100")]
    [InlineData("  Z9  ", "Z9")]
    public void Parse_ValidAddress_NormalizesToUpperCase(string raw, string expected)
    {
        var address = CellAddress.Parse(raw);

        address.Value.Should().Be(expected);
    }

    [Theory]
    [InlineData("A1")]
    [InlineData("AA100")]
    [InlineData("z9")]
    public void IsValid_ValidAddress_ReturnsTrue(string raw)
    {
        CellAddress.IsValid(raw).Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1")]
    [InlineData("A")]
    [InlineData("A0")]
    [InlineData("1A")]
    [InlineData("A1B")]
    [InlineData("A 1")]
    [InlineData("A1+B2")]
    [InlineData(null)]
    public void IsValid_InvalidAddress_ReturnsFalse(string? raw)
    {
        CellAddress.IsValid(raw).Should().BeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData("A0")]
    [InlineData("12")]
    [InlineData(null)]
    public void Parse_InvalidAddress_Throws(string? raw)
    {
        var act = () => CellAddress.Parse(raw);

        act.Should().Throw<InvalidCellAddressException>();
    }

    [Fact]
    public void Equality_IsCaseInsensitiveOnNormalizedValue()
    {
        var first = CellAddress.Parse("a1");
        var second = CellAddress.Parse("A1");

        first.Should().Be(second);
        first.GetHashCode().Should().Be(second.GetHashCode());
    }
}
