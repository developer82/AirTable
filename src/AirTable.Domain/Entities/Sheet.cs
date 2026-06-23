using AirTable.Domain.Enums;
using AirTable.Domain.Exceptions;
using AirTable.Domain.Formulas;
using AirTable.Domain.ValueObjects;

namespace AirTable.Domain.Entities;

/// <summary>
/// The in-memory spreadsheet aggregate. Manages an unbounded grid of typed <see cref="Cell"/>s and
/// exposes get/set operations. Formula and reference cells are resolved recursively at read time;
/// a per-evaluation <see cref="HashSet{T}"/> of visited cells detects circular references.
/// </summary>
/// <remarks>
/// All mutating and reading operations are guarded by an internal lock so the cached single instance
/// can be shared safely across concurrent requests.
/// </remarks>
public sealed class Sheet
{
    private readonly Dictionary<string, Cell> _cells = new(StringComparer.OrdinalIgnoreCase);
    private readonly Lock _gate = new();

    /// <summary>
    /// Sets a cell's raw value, classifying its type and maintaining the reverse-reference
    /// (<see cref="Cell.ReferencedBy"/>) links for dependency tracking.
    /// </summary>
    /// <exception cref="InvalidCellAddressException">When <paramref name="address"/> is malformed.</exception>
    /// <exception cref="InvalidCellFormatException">When <paramref name="rawValue"/> cannot be classified.</exception>
    public void SetCell(string address, string? rawValue)
    {
        var normalized = CellAddress.Normalize(address);
        var raw = (rawValue ?? string.Empty).Trim();
        var type = FormulaParser.Classify(raw);

        lock (_gate)
        {
            if (_cells.TryGetValue(normalized, out var existing))
            {
                // Detach the cell from the targets it previously referenced.
                DetachReferences(normalized, existing);
                existing.Update(raw, type);
            }
            else
            {
                existing = new Cell(normalized, raw, type);
                _cells[normalized] = existing;
            }

            // Attach reverse-reference links for the new targets, creating placeholders as needed.
            foreach (var target in FormulaParser.ExtractReferences(raw, type))
            {
                GetOrCreateCell(target).ReferencedBy[normalized] = existing;
            }
        }
    }

    /// <summary>
    /// Computes the numeric value of a cell. Unset or empty cells evaluate to zero.
    /// </summary>
    /// <exception cref="InvalidCellAddressException">When <paramref name="address"/> is malformed.</exception>
    /// <exception cref="CircularReferenceException">When the cell participates in a reference cycle.</exception>
    public decimal GetValue(string address)
    {
        var normalized = CellAddress.Normalize(address);

        lock (_gate)
        {
            return Evaluate(normalized, new HashSet<string>(StringComparer.OrdinalIgnoreCase));
        }
    }

    /// <summary>
    /// Returns the addresses of the cells that currently reference the given cell (its direct dependents),
    /// sourced from the target cell's <see cref="Cell.ReferencedBy"/> map.
    /// </summary>
    public IReadOnlyCollection<string> GetReferencingCells(string address)
    {
        var normalized = CellAddress.Normalize(address);

        lock (_gate)
        {
            return _cells.TryGetValue(normalized, out var cell)
                ? cell.ReferencedBy.Keys.ToList()
                : Array.Empty<string>();
        }
    }

    /// <summary>
    /// Returns a snapshot of every explicitly-set cell with its computed value. Cells that cannot be
    /// evaluated (e.g. circular references) report a null value plus an error message.
    /// </summary>
    public IReadOnlyList<CellSnapshot> GetSnapshot()
    {
        lock (_gate)
        {
            var snapshots = new List<CellSnapshot>();

            foreach (var cell in _cells.Values)
            {
                // Skip placeholder cells that were auto-created only to track references.
                if (cell.Type == CellType.Empty)
                {
                    continue;
                }

                decimal? value;
                string? error = null;
                try
                {
                    value = Evaluate(cell.Address, new HashSet<string>(StringComparer.OrdinalIgnoreCase));
                }
                catch (CircularReferenceException ex)
                {
                    value = null;
                    error = ex.Message;
                }

                snapshots.Add(new CellSnapshot(cell.Address, cell.RawValue, cell.Type, value, error));
            }

            return snapshots
                .OrderBy(snapshot => snapshot.Address, StringComparer.Ordinal)
                .ToList();
        }
    }

    private decimal Evaluate(string address, HashSet<string> visited)
    {
        if (!visited.Add(address))
        {
            throw new CircularReferenceException(address);
        }

        try
        {
            if (!_cells.TryGetValue(address, out var cell))
            {
                return 0m;
            }

            switch (cell.Type)
            {
                case CellType.Empty:
                {
                    return 0m;
                }

                case CellType.Value:
                {
                    return FormulaParser.ParseNumber(cell.RawValue);
                }

                case CellType.Ref:
                {
                    var target = FormulaParser.ExtractReferences(cell.RawValue, cell.Type)[0];
                    return Evaluate(target, visited);
                }

                case CellType.Formula:
                {
                    var sum = 0m;
                    foreach (var token in FormulaParser.Tokenize(cell.RawValue))
                    {
                        if (FormulaParser.TryParseNumber(token, out var number))
                        {
                            sum += number;
                        }
                        else
                        {
                            sum += Evaluate(CellAddress.Normalize(token), visited);
                        }
                    }

                    return sum;
                }

                default:
                {
                    return 0m;
                }
            }
        }
        finally
        {
            // Backtrack so cells legitimately reached via multiple distinct paths are not
            // mistaken for cycles (e.g. C1 = A1 + B1 where B1 = A1).
            visited.Remove(address);
        }
    }

    private void DetachReferences(string ownerAddress, Cell owner)
    {
        foreach (var target in FormulaParser.ExtractReferences(owner.RawValue, owner.Type))
        {
            if (_cells.TryGetValue(target, out var targetCell))
            {
                targetCell.ReferencedBy.Remove(ownerAddress);
            }
        }
    }

    private Cell GetOrCreateCell(string normalizedAddress)
    {
        if (!_cells.TryGetValue(normalizedAddress, out var cell))
        {
            cell = new Cell(normalizedAddress, string.Empty, CellType.Empty);
            _cells[normalizedAddress] = cell;
        }

        return cell;
    }
}
