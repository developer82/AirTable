namespace AirTable.Domain.Exceptions;

/// <summary>
/// Thrown when a cell address does not match the expected format (column letters followed by a row number, e.g. <c>A1</c>).
/// </summary>
public sealed class InvalidCellAddressException : DomainException
{
    public InvalidCellAddressException(string address)
        : base($"'{address}' is not a valid cell address. Expected format is column letters followed by a row number, e.g. 'A1'.")
    {
        Address = address;
    }

    /// <summary>The offending address.</summary>
    public string Address { get; }
}
