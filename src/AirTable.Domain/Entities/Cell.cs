using AirTable.Domain.Enums;

namespace AirTable.Domain.Entities;

/// <summary>
/// A single spreadsheet cell. Holds its raw input, classified <see cref="CellType"/>, and a dictionary of
/// the cells that reference it (keyed by their address), enabling dependency tracking per the requirements.
/// </summary>
public sealed class Cell
{
    /// <summary>
    /// The cells that reference this cell, keyed by their (normalized) address.
    /// Maintained by the owning <see cref="Sheet"/>.
    /// </summary>
    public Dictionary<string, Cell> ReferencedBy { get; } = new(StringComparer.OrdinalIgnoreCase);

    public Cell(string address, string rawValue, CellType type)
    {
        Address = address;
        RawValue = rawValue;
        Type = type;
    }

    /// <summary>The normalized (upper-case) address of this cell, e.g. <c>A1</c>.</summary>
    public string Address { get; }

    /// <summary>The raw, user-supplied value, e.g. <c>5</c>, <c>B3</c>, or <c>A3+B6+88</c>.</summary>
    public string RawValue { get; private set; }

    /// <summary>The classified type of this cell.</summary>
    public CellType Type { get; private set; }

    /// <summary>Replaces this cell's content. Used by the owning <see cref="Sheet"/> on update.</summary>
    internal void Update(string rawValue, CellType type)
    {
        RawValue = rawValue;
        Type = type;
    }
}
