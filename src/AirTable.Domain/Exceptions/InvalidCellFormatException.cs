namespace AirTable.Domain.Exceptions;

/// <summary>
/// Thrown when a cell's raw value cannot be classified as a number, a reference, or a plus-only formula.
/// </summary>
public sealed class InvalidCellFormatException : DomainException
{
    public InvalidCellFormatException(string rawValue)
        : base($"'{rawValue}' is not a valid cell value. Expected a number (e.g. '5.7'), a reference (e.g. 'B3'), or a plus-only formula (e.g. 'A3+B6+88').")
    {
        RawValue = rawValue;
    }

    /// <summary>The offending raw value.</summary>
    public string RawValue { get; }
}
