using AirTable.API.Contracts.Requests;
using FastEndpoints;
using FluentValidation;

namespace AirTable.API.Contracts.Validators;

/// <summary>Validates that login credentials are present.</summary>
public sealed class LoginRequestValidator : Validator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(request => request.Username)
            .NotEmpty()
            .WithMessage("Username is required.");

        RuleFor(request => request.Password)
            .NotEmpty()
            .WithMessage("Password is required.");
    }
}
