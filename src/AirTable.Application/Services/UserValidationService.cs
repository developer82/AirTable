using AirTable.Domain.Entities;
using AirTable.Interfaces.Persistence;
using AirTable.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace AirTable.Application.Services;

/// <summary>
/// Validates user credentials against persisted users.
/// </summary>
/// <remarks>
/// Passwords are compared as plain text per the project requirements. This is intentionally not
/// production-grade; a real deployment should store and compare salted password hashes.
/// </remarks>
public sealed class UserValidationService : IUserValidationService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserValidationService> _logger;

    public UserValidationService(IUserRepository userRepository, ILogger<UserValidationService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<User?> ValidateCredentialsAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                _logger.LogWarning("Login attempt with missing username or password.");
                return null;
            }

            var user = await _userRepository.GetByUsernameAsync(username, cancellationToken);

            if (user is null)
            {
                _logger.LogWarning("Login attempt for unknown user '{Username}'.", username);
                return null;
            }

            if (!string.Equals(user.Password, password, StringComparison.Ordinal))
            {
                _logger.LogWarning("Login attempt with invalid password for user '{Username}'.", username);
                return null;
            }

            _logger.LogInformation("User '{Username}' validated successfully.", username);
            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating credentials for user '{Username}'.", username);
            throw;
        }
    }
}
