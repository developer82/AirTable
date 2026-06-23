using AirTable.API.Contracts.Requests;
using AirTable.Domain.Exceptions;
using AirTable.Interfaces.Services;
using FastEndpoints;
using Microsoft.Extensions.Logging;

namespace AirTable.API.Endpoints.Cells;

/// <summary>
/// Sets a cell's raw value (number, reference, or plus-only formula). Requires a valid bearer token.
/// </summary>
public sealed class SetCellEndpoint : Endpoint<SetCellRequest>
{
    private readonly ISheetService _sheetService;
    private readonly ILogger<SetCellEndpoint> _logger;

    public SetCellEndpoint(ISheetService sheetService, ILogger<SetCellEndpoint> logger)
    {
        _sheetService = sheetService;
        _logger = logger;
    }

    public override void Configure()
    {
        Post("/cells/{address}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(SetCellRequest request, CancellationToken ct)
    {
        try
        {
            await _sheetService.SetCellAsync(request.Address, request.Value, ct);
            await Send.NoContentAsync(ct);
        }
        catch (InvalidCellAddressException ex)
        {
            _logger.LogWarning(ex, "Rejected set for invalid address '{Address}'.", request.Address);
            AddError(ex.Message);
            await Send.ErrorsAsync(StatusCodes.Status400BadRequest, ct);
        }
        catch (InvalidCellFormatException ex)
        {
            _logger.LogWarning(ex, "Rejected set with invalid value '{Value}'.", request.Value);
            AddError(ex.Message);
            await Send.ErrorsAsync(StatusCodes.Status400BadRequest, ct);
        }
    }
}
