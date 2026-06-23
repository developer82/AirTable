using AirTable.Application.Services;
using AirTable.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AirTable.Application;

/// <summary>
/// Registers Application-layer services (business logic) into the DI container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds Application-layer services: user validation and spreadsheet operations.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUserValidationService, UserValidationService>();
        services.AddScoped<ISheetService, SheetService>();

        return services;
    }
}
