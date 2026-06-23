using AirTable.API.Contracts.Requests;
using AirTable.API.Contracts.Responses;
using AirTable.Interfaces.Services;
using FastEndpoints;
using Microsoft.Extensions.Logging;

namespace AirTable.API.Endpoints.Auth;

/// <summary>
/// Authenticates a user and issues a JWT bearer token.
/// </summary>
public sealed class LoginEndpoint : Endpoint<LoginRequest, LoginResponse>
{
    private readonly IUserValidationService _userValidationService;
    private readonly ITokenService _tokenService;
    private readonly ILogger<LoginEndpoint> _logger;

    public LoginEndpoint(
        IUserValidationService userValidationService,
        ITokenService tokenService,
        ILogger<LoginEndpoint> logger)
    {
        _userValidationService = userValidationService;
        _tokenService = tokenService;
        _logger = logger;
    }

    public override void Configure()
    {
        Post("/login");
        AllowAnonymous();
    }

    public override async Task HandleAsync(LoginRequest request, CancellationToken ct)
    {
        try
        {
            _logger.LogInformation("Login requested for user '{Username}'.", request.Username);

            var user = await _userValidationService.ValidateCredentialsAsync(request.Username, request.Password, ct);

            if (user is null)
            {
                await Send.UnauthorizedAsync(ct);
                return;
            }

            var token = _tokenService.CreateToken(user);
            await Send.OkAsync(new LoginResponse { Token = token }, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login failed for user '{Username}'.", request.Username);
            throw;
        }
    }
}
