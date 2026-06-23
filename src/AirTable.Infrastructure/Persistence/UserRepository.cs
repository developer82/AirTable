using AirTable.Domain.Entities;
using AirTable.Interfaces.Persistence;
using Dapper;
using Microsoft.Extensions.Logging;

namespace AirTable.Infrastructure.Persistence;

/// <summary>
/// Dapper-backed read access to persisted users.
/// </summary>
public sealed class UserRepository : IUserRepository
{
    private const string SelectByUsername = """
        SELECT Id, Name, Username, Password
        FROM Users
        WHERE Username = @Username;
        """;

    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ILogger<UserRepository> _logger;

    public UserRepository(IDbConnectionFactory connectionFactory, ILogger<UserRepository> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

            var row = await connection.QuerySingleOrDefaultAsync<UserRow>(SelectByUsername, new { Username = username });

            return row is null
                ? null
                : new User(row.Id, row.Name, row.Username, row.Password);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load user '{Username}'.", username);
            throw;
        }
    }

    private sealed record UserRow(long Id, string Name, string Username, string Password);
}
