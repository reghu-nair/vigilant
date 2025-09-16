# Copilot Instructions for vigilant-api

## Project Overview
This is an ASP.NET Core Web API project targeting .NET 9.0. The main entry point is `Program.cs`, which configures the web host, registers controllers, and sets up OpenAPI for development environments. The project structure is minimal and follows standard ASP.NET conventions.

## Architecture & Major Components
- **Controllers**: All API endpoints are defined in the `Controllers/` directory. Example: `WeatherForecastController.cs`.
- **Models**: Data models (e.g., `WeatherForecast.cs`) are located at the root or in dedicated folders.
- **Configuration**: App settings are managed via `appsettings.json` and `appsettings.Development.json`.
- **Startup**: `Program.cs` uses the minimal hosting model. Service registration and middleware configuration are done inline.

## Developer Workflows
- **Build**: Use `dotnet build` from the project root (`src/vigilant-api`).
- **Run**: Use `dotnet run` to start the API locally. HTTPS redirection is enabled by default.
- **Test**: No test project detected. If tests are added, place them in a sibling `Tests/` directory and use `dotnet test`.
- **Debug**: Launch profiles are defined in `Properties/launchSettings.json`.
- **OpenAPI**: Swagger/OpenAPI UI is available in development mode via `/swagger` (enabled by `app.MapOpenApi()`).

## Patterns & Conventions
- **Service Registration**: All services are registered in `Program.cs` using the builder pattern.
- **Environment-Specific Behavior**: OpenAPI is only mapped in development (`app.Environment.IsDevelopment()`).
- **Authorization**: `app.UseAuthorization()` is present, but no authentication scheme is configured by default.
- **Controllers Mapping**: All controllers are mapped via `app.MapControllers()`.

## Integration Points
- **External Dependencies**: Uses ASP.NET Core and OpenAPI (via `AddOpenApi`).
- **No custom middleware or cross-component communication detected.**

## Examples
- To add a new API endpoint, create a controller in `Controllers/` and decorate it with `[ApiController]` and route attributes.
- To add configuration, update `appsettings.json` and access via `IConfiguration`.

## Key Files
- `Program.cs`: Main entry, service/middleware setup
- `Controllers/WeatherForecastController.cs`: Example controller
- `WeatherForecast.cs`: Example model
- `appsettings.json`: Configuration

## Notes
- No custom rules, agent instructions, or README detected.
- Follow standard ASP.NET Core patterns unless project-specific conventions are introduced.

---
For questions or unclear conventions, ask for clarification or examples from the user.
