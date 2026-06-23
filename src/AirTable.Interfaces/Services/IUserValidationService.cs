using AirTable.Domain.Entities;

namespace AirTable.Interfaces.Services;

/// <summary>
/// Validates user credentials at login.
/// </summary>
public interface IUserValidationService
{
    /// <summary>Returns the matching user when the credentials are valid, otherwise null.</summary>
    Task<User?> ValidateCredentialsAsync(string username, string password, CancellationToken cancellationToken = default);
}
