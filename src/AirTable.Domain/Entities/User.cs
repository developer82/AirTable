namespace AirTable.Domain.Entities;

/// <summary>
/// An application user. Credentials are validated at login to issue an access token.
/// </summary>
public sealed class User
{
    public User(long id, string name, string username, string password)
    {
        Id = id;
        Name = name;
        Username = username;
        Password = password;
    }

    /// <summary>Database identity.</summary>
    public long Id { get; }

    /// <summary>Display name.</summary>
    public string Name { get; }

    /// <summary>Unique login name.</summary>
    public string Username { get; }

    /// <summary>
    /// The user's password. Stored in plain text per the project requirements;
    /// this is intentionally not production-grade and should be hashed for real deployments.
    /// </summary>
    public string Password { get; }
}
