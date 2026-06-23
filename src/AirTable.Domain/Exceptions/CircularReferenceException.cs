namespace AirTable.Domain.Exceptions;

/// <summary>
/// Thrown when evaluating a cell revisits a cell already on the current evaluation path,
/// indicating a circular reference (e.g. <c>A1 = B1</c> and <c>B1 = A1</c>).
/// </summary>
public sealed class CircularReferenceException : DomainException
{
    public CircularReferenceException(string address)
        : base($"Circular reference detected while evaluating cell '{address}'.")
    {
        Address = address;
    }

    /// <summary>The address at which the cycle was detected.</summary>
    public string Address { get; }
}
