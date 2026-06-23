using AirTable.API.Contracts.Responses;
using AirTable.Interfaces.Services;
using FastEndpoints;
using Microsoft.Extensions.Logging;

namespace AirTable.API.Endpoints.Sheet;

/// <summary>
/// Returns the full sheet state: every set cell with its computed value. Requires a valid bearer token.
/// </summary>
public sealed class GetSheetEndpoint : EndpointWithoutRequest<SheetResponse>
{
    private readonly ISheetService _sheetService;
    private readonly ILogger<GetSheetEndpoint> _logger;

    public GetSheetEndpoint(ISheetService sheetService, ILogger<GetSheetEndpoint> logger)
    {
        _sheetService = sheetService;
        _logger = logger;
    }

    public override void Configure()
    {
        Get("/sheet");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        try
        {
            var snapshot = await _sheetService.GetSheetAsync(ct);

            var response = new SheetResponse
            {
                Cells = snapshot
                    .Select(cell => new SheetCellResponse
                    {
                        Address = cell.Address,
                        RawValue = cell.RawValue,
                        Type = cell.Type.ToString(),
                        Value = cell.ComputedValue,
                        Error = cell.Error
                    })
                    .ToList()
            };

            await Send.OkAsync(response, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to return sheet state.");
            throw;
        }
    }
}
