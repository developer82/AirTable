using System.Text.RegularExpressions;
using AirTable.Domain.Exceptions;

namespace AirTable.Domain.ValueObjects;

/// <summary>
/// An immutable, validated spreadsheet cell address (column letters + row number, e.g. <c>A1</c>, <c>AA100</c>).
/// Addresses are case-insensitive and stored in upper case. Rows and columns are unbounded.
/// </summary>
public sealed partial class CellAddress : IEquatable<CellAddress>
{
    [GeneratedRegex(@"^[A-Za-z]+[1-9][0-9]*$", RegexOptions.CultureInvariant)]
    private static partial Regex AddressPattern();

    private CellAddress(string value)
    {
        Value = value;
    }

    /// <summary>The normalized (upper-case) address text.</summary>
    public string Value { get; }

    /// <summary>
    /// Parses and validates a raw address, returning a normalized <see cref="CellAddress"/>.
    /// </summary>
    /// <exception cref="InvalidCellAddressException">When the address is null, empty, or malformed.</exception>
    public static CellAddress Parse(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            throw new InvalidCellAddressException(raw ?? string.Empty);
        }

        var trimmed = raw.Trim();
        if (!AddressPattern().IsMatch(trimmed))
        {
            throw new InvalidCellAddressException(raw);
        }

        return new CellAddress(trimmed.ToUpperInvariant());
    }

    /// <summary>Returns whether the supplied raw text is a valid cell address.</summary>
    public static bool IsValid(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return false;
        }

        return AddressPattern().IsMatch(raw.Trim());
    }

    /// <summary>Convenience helper returning the normalized address string.</summary>
    /// <exception cref="InvalidCellAddressException">When the address is malformed.</exception>
    public static string Normalize(string? raw)
    {
        return Parse(raw).Value;
    }

    public bool Equals(CellAddress? other)
    {
        return other is not null && string.Equals(Value, other.Value, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj)
    {
        return obj is CellAddress other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode(StringComparison.Ordinal);
    }

    public override string ToString()
    {
        return Value;
    }
}
