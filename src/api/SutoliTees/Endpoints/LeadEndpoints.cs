using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;

namespace SutoliTees.Endpoints;

public static class LeadEndpoints
{
    public static IServiceCollection AddLeadEndpoints(this IServiceCollection services) =>
        services
            .AddScoped<EmployeeRepository>()
            .AddScoped<LeadRepository>()
            .AddScoped<CallerResolver>();

    public static void MapLeadEndpoints(this WebApplication app)
    {
        app.MapPatch("/leads/{id:guid}/stage", MoveStageAsync)
            .RequireAuthorization(RoutePolicies.OwnerManagerSalesperson)
            .WithTags("Leads")
            .WithName("MoveLeadStage")
            .WithSummary("Moves one of the caller's leads forward to the next stage, or to lost with a reason. A closed lead never moves again.")
            .Produces<LeadResponse>(StatusCodes.Status200OK)
            .Produces<ApiErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ApiErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity);
    }

    private static async Task<IResult> MoveStageAsync(
        Guid id,
        MoveStageRequest? request,
        CallerResolver callers,
        LeadRepository leads,
        IClock clock,
        CancellationToken cancellationToken)
    {
        // Order of checks (design pass 2, pass 5): caller identity, then the role check (403, the
        // route's authorization policy), then the lookup (404), then the move (422). So a bad
        // stage cannot reveal whether a lead exists.
        var caller = await callers.ResolveAsync(cancellationToken);
        var lead = await leads.GetVisibleForUpdateAsync(id, caller, cancellationToken);

        lead.MoveTo(request?.Stage, request?.Reason, request?.Amount, clock.UtcNow);
        await leads.SaveAsync(cancellationToken);

        return Results.Ok(LeadResponse.From(lead));
    }
}
