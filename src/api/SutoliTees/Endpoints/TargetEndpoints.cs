using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Targets;

namespace SutoliTees.Endpoints;

public static class TargetEndpoints
{
    public static IServiceCollection AddTargetEndpoints(this IServiceCollection services) =>
        services
            .AddScoped<TargetReader>()
            .AddScoped<CallerResolver>();

    public static void MapTargetEndpoints(this WebApplication app)
    {
        app.MapGet("/targets/me", GetMineAsync)
            .RequireAuthorization(RoutePolicies.SalesManagerSalesperson)
            .WithTags("Targets")
            .WithName("GetMyTarget")
            .WithSummary("The caller's own target for the current Dhaka month (null when none) and their won revenue.")
            .Produces<MonthlyTargetResponse>(StatusCodes.Status200OK)
            .Produces<ApiErrorResponse>(StatusCodes.Status403Forbidden);
    }

    private static async Task<IResult> GetMineAsync(
        CallerResolver callers,
        TargetReader reader,
        IClock clock,
        CompanyTimeZone zone,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(cancellationToken);

        // The current Dhaka month only: the route has no month= parameter (ADR 0025).
        var todayDhaka = zone.CompanyDate(clock.UtcNow);
        var window = MonthParser.Window(MonthParser.Current(todayDhaka), zone);

        return Results.Ok(await reader.ReadMineAsync(caller, window, cancellationToken));
    }
}
