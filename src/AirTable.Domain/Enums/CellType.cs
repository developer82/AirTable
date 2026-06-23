namespace AirTable.Domain.Enums;

/// <summary>
/// The supported kinds of a spreadsheet cell.
/// </summary>
public enum CellType
{
    /// <summary>An unset cell. Evaluates to zero.</summary>
    Empty = 0,

    /// <summary>A literal numeric value, e.g. <c>5</c>, <c>5.7</c>, <c>400</c>.</summary>
    Value = 1,

    /// <summary>A reference to another single cell, e.g. <c>B3</c>, <c>F9</c>.</summary>
    Ref = 2,

    /// <summary>A plus-only formula combining numbers and/or references, e.g. <c>A3+B6+88</c>.</summary>
    Formula = 3
}
