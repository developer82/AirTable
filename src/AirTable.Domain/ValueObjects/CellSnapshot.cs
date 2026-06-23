using AirTable.Domain.Enums;

namespace AirTable.Domain.ValueObjects;

/// <summary>
/// An immutable point-in-time view of a single cell, including its computed value.
/// Used to render the full sheet state. <see cref="ComputedValue"/> is null when the cell
/// could not be evaluated (e.g. it participates in a circular reference), in which case
/// <see cref="Error"/> describes why.
/// </summary>
public sealed record CellSnapshot(
    string Address,
    string RawValue,
    CellType Type,
    decimal? ComputedValue,
    string? Error);
