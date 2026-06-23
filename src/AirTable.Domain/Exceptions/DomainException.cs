namespace AirTable.Domain.Exceptions;

/// <summary>
/// Base type for all domain-level errors. Lets callers (e.g. API error handling)
/// distinguish expected business-rule violations from unexpected failures.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message)
        : base(message)
    {
    }

    protected DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
