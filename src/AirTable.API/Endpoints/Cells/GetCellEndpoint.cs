using AirTable.API.Contracts.Responses;
using AirTable.Domain.Exceptions;
using AirTable.Domain.ValueObjects;
using AirTable.Interfaces.Services;
using FastEndpoints;
using Microsoft.Extensions.Logging;

namespace AirTable.API.Endpoints.Cells;

/// <summary>
/// Returns the computed value of a cell. Requires a valid bearer token.
/// </summary>
public sealed class GetCellEndpoint : EndpointWithoutRequest<CellValueResponse>
{
    private readonly ISheetService _sheetService;
    private readonly ILogger<GetCellEndpoint> _logger;

    public GetCellEndpoint(ISheetService sheetService, ILogger<GetCellEndpoint> logger)
    {
        _sheetService = sheetService;
        _logger = logger;
    }

    public override void Configure()
    {
        Get("/cells/{address}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var address = Route<string>("address") ?? string.Empty;

        try
        {
            var value = await _sheetService.GetCellValueAsync(address, ct);

            await Send.OkAsync(
                new CellValueResponse
                {
                    Address = CellAddress.Normalize(address),
                    Value = value
                },
                ct);
        }
        catch (InvalidCellAddressException ex)
        {
            _logger.LogWarning(ex, "Rejected get for invalid address '{Address}'.", address);
            AddError(ex.Message);
            await Send.ErrorsAsync(StatusCodes.Status400BadRequest, ct);
        }
        catch (CircularReferenceException ex)
        {
            _logger.LogWarning(ex, "Circular reference while evaluating '{Address}'.", address);
            AddError(ex.Message);
            await Send.ErrorsAsync(StatusCodes.Status409Conflict, ct);
        }
    }
}
