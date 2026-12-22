using SutoliTees.Contracts;

namespace SutoliTees.Endpoints;

/// <summary>
/// The health endpoint. It is the only route mapped today, and it is what the compose health
/// check waits on — the API is not "up" when the process starts, it is up when the migrations
/// have been applied and the seed has landed.
/// </summary>
public static class HealthEndpoints
{
    public static void MapHealthEndpoints(this WebApplication app)
    {
        app.MapGet("/health", () => Results.Ok(new HealthResponse()))
            .AllowAnonymous()
            .WithTags("Health")
            .WithName("Health")
            .WithSummary("Whether the service is up. No token is needed.")
            .Produces<HealthResponse>(StatusCodes.Status200OK);
    }
}
