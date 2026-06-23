namespace AirTable.API.Contracts.Responses;

/// <summary>The computed value of a single cell.</summary>
public sealed class CellValueResponse
{
    /// <summary>The normalized cell address.</summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>The computed numeric value of the cell.</summary>
    public decimal Value { get; set; }
}
