namespace AirTable.API.Contracts.Requests;

/// <summary>Request to set a cell's value. <see cref="Address"/> is bound from the route, <see cref="Value"/> from the body.</summary>
public sealed class SetCellRequest
{
    /// <summary>The target cell address, e.g. <c>A1</c>. Bound from the route.</summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>The raw cell value: a number, a reference (e.g. <c>B3</c>), or a plus-only formula (e.g. <c>A3+B6+88</c>).</summary>
    public string Value { get; set; } = string.Empty;
}
