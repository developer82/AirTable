using System.Globalization;
using AirTable.Domain.Entities;
using AirTable.Infrastructure.Configuration;
using AirTable.Interfaces.Services;
using FastEndpoints.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AirTable.Infrastructure.Security;

/// <summary>
/// Issues signed JWT bearer tokens using FastEndpoints.Security.
/// </summary>
public sealed class JwtTokenService : ITokenService
{
    private readonly JwtOptions _options;
    private readonly ILogger<JwtTokenService> _logger;

    public JwtTokenService(IOptions<JwtOptions> options, ILogger<JwtTokenService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public string CreateToken(User user)
    {
        try
        {
            var token = JwtBearer.CreateToken(options =>
            {
                options.SigningKey = _options.JwtSigningKey;
                options.ExpireAt = DateTime.UtcNow.AddMinutes(_options.ExpiryMinutes);
                options.User["id"] = user.Id.ToString(CultureInfo.InvariantCulture);
                options.User["username"] = user.Username;
                options.User["name"] = user.Name;
            });

            _logger.LogInformation("Issued access token for user '{Username}'.", user.Username);
            return token;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create token for user '{Username}'.", user.Username);
            throw;
        }
    }
}
