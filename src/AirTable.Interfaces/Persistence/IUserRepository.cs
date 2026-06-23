using AirTable.Domain.Entities;

namespace AirTable.Interfaces.Persistence;

/// <summary>
/// Read access to persisted users.
/// </summary>
public interface IUserRepository
{
    /// <summary>Returns the user with the given username, or null if none exists.</summary>
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
