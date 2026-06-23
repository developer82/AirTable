using AirTable.Domain.Entities;

namespace AirTable.Interfaces.Services;

/// <summary>
/// Issues access tokens for authenticated users.
/// </summary>
public interface ITokenService
{
    /// <summary>Creates a signed JWT bearer token for the given user.</summary>
    string CreateToken(User user);
}
