using AirTable.API;
using AirTable.Application;
using AirTable.Infrastructure;
using AirTable.Interfaces.Persistence;
using FastEndpoints;
using FastEndpoints.Swagger;

var builder = WebApplication.CreateBuilder(args);

// Register services per layer (each layer owns its DI registrations).
builder.Services
    .AddApi(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Ensure the database schema exists and the sample user is seeded before serving traffic.
using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>();
    await initializer.InitializeAsync();
}

app.UseAuthentication()
   .UseAuthorization();

app.UseFastEndpoints()
   .UseSwaggerGen();

await app.RunAsync();

/// <summary>
/// Exposed so integration tests can reference the entry point via WebApplicationFactory.
/// </summary>
public partial class Program;
