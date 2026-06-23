namespace AirTable.API.Contracts.Responses;

/// <summary>The full state of the sheet: every set cell with its computed value.</summary>
public sealed class SheetResponse
{
    /// <summary>The cells that make up the sheet.</summary>
    public IReadOnlyList<SheetCellResponse> Cells { get; set; } = [];
}

/// <summary>A single cell within the full sheet state.</summary>
public sealed class SheetCellResponse
{
    /// <summary>The normalized cell address.</summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>The raw, user-supplied value.</summary>
    public string RawValue { get; set; } = string.Empty;

    /// <summary>The cell type: <c>Value</c>, <c>Ref</c>, or <c>Formula</c>.</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>The computed value, or null when the cell could not be evaluated.</summary>
    public decimal? Value { get; set; }

    /// <summary>Describes why the cell could not be evaluated, when applicable.</summary>
    public string? Error { get; set; }
}
