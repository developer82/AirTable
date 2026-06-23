using System.Globalization;
using AirTable.Domain.Enums;
using AirTable.Domain.Exceptions;
using AirTable.Domain.ValueObjects;

namespace AirTable.Domain.Formulas;

/// <summary>
/// Pure parsing helpers shared by the <see cref="Entities.Sheet"/> for classifying raw cell input,
/// tokenizing plus-only formulas, and extracting the references a cell points to.
/// </summary>
/// <remarks>
/// The grammar is deliberately small (numbers, single references, and the plus operator) and isolated
/// here so additional operators can be introduced in a later phase with minimal disruption.
/// </remarks>
public static class FormulaParser
{
    private const char OperatorPlus = '+';

    private static readonly NumberStyles NumberFormat = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    /// <summary>
    /// Determines the <see cref="CellType"/> of a raw cell value.
    /// </summary>
    /// <exception cref="InvalidCellFormatException">When the value is neither a number, a reference, nor a valid plus-only formula.</exception>
    public static CellType Classify(string? rawValue)
    {
        var raw = (rawValue ?? string.Empty).Trim();

        if (raw.Length == 0)
        {
            return CellType.Empty;
        }

        if (TryParseNumber(raw, out _))
        {
            return CellType.Value;
        }

        if (CellAddress.IsValid(raw))
        {
            return CellType.Ref;
        }

        // A formula must contain at least one '+' and every operand must be a number or a reference.
        if (raw.Contains(OperatorPlus) && AreAllTokensValid(raw))
        {
            return CellType.Formula;
        }

        throw new InvalidCellFormatException(rawValue ?? string.Empty);
    }

    /// <summary>Splits a formula into trimmed operand tokens.</summary>
    public static IReadOnlyList<string> Tokenize(string rawValue)
    {
        return rawValue
            .Split(OperatorPlus, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    /// <summary>Attempts to parse a token as an invariant-culture decimal number.</summary>
    public static bool TryParseNumber(string? token, out decimal value)
    {
        return decimal.TryParse(token, NumberFormat, CultureInfo.InvariantCulture, out value);
    }

    /// <summary>Parses a token as an invariant-culture decimal number.</summary>
    /// <exception cref="InvalidCellFormatException">When the token is not a valid number.</exception>
    public static decimal ParseNumber(string token)
    {
        if (!TryParseNumber(token, out var value))
        {
            throw new InvalidCellFormatException(token);
        }

        return value;
    }

    /// <summary>
    /// Returns the normalized addresses that a cell of the given type references.
    /// Numbers and empty cells reference nothing.
    /// </summary>
    public static IReadOnlyList<string> ExtractReferences(string rawValue, CellType cellType)
    {
        switch (cellType)
        {
            case CellType.Ref:
            {
                return new[] { CellAddress.Normalize(rawValue) };
            }

            case CellType.Formula:
            {
                var references = new List<string>();
                foreach (var token in Tokenize(rawValue))
                {
                    if (!TryParseNumber(token, out _))
                    {
                        references.Add(CellAddress.Normalize(token));
                    }
                }

                return references;
            }

            default:
            {
                return Array.Empty<string>();
            }
        }
    }

    private static bool AreAllTokensValid(string rawValue)
    {
        // Split without discarding empties so malformed operands (e.g. a trailing or leading '+')
        // are detected rather than silently dropped.
        var tokens = rawValue.Split(OperatorPlus);
        if (tokens.Length < 2)
        {
            return false;
        }

        foreach (var rawToken in tokens)
        {
            var token = rawToken.Trim();
            if (token.Length == 0)
            {
                return false;
            }

            if (!TryParseNumber(token, out _) && !CellAddress.IsValid(token))
            {
                return false;
            }
        }

        return true;
    }
}
