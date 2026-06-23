using AirTable.API.Contracts.Requests;
using AirTable.Domain.ValueObjects;
using FastEndpoints;
using FluentValidation;

namespace AirTable.API.Contracts.Validators;

/// <summary>Validates a set-cell request: a well-formed address and a non-empty value.</summary>
public sealed class SetCellRequestValidator : Validator<SetCellRequest>
{
    public SetCellRequestValidator()
    {
        RuleFor(request => request.Address)
            .NotEmpty()
            .WithMessage("Cell address is required.")
            .Must(CellAddress.IsValid)
            .WithMessage("Cell address must be column letters followed by a row number, e.g. 'A1'.");

        RuleFor(request => request.Value)
            .NotEmpty()
            .WithMessage("Cell value is required.");
    }
}
