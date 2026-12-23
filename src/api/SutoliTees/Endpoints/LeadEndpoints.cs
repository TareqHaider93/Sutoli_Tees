using Microsoft.AspNetCore.Mvc;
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
            .WithTags("Leads")
            .WithName("MoveLeadStage")
            .WithSummary("Moves one of the caller's leads to one of the five stages. A lost lead needs a reason.")
            .Produces<LeadResponse>(StatusCodes.Status200OK)
            .Produces<ApiErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity);
    }

    // ADR 0011: the caller is named by an explicit header until sign-in connects, then by the
    // token's employee_id claim. It is trusted as given until then.
    private static async Task<IResult> MoveStageAsync(
        Guid id,
        MoveStageRequest? request,
        [FromHeader(Name = CallerResolver.Header)] string? employeeId,
        CallerResolver callers,
        LeadRepository leads,
        IClock clock,
        CancellationToken cancellationToken)
    {
        // The lookup comes before the move is checked, so a bad stage cannot reveal whether a
        // lead exists.
        var caller = await callers.ResolveAsync(employeeId, cancellationToken) ?? throw LeadRepository.NoSuchLead();
        var lead = await leads.GetVisibleForUpdateAsync(id, caller, cancellationToken);

        lead.MoveTo(request?.Stage, request?.Reason, clock.UtcNow);
        await leads.SaveAsync(cancellationToken);

        return Results.Ok(LeadResponse.From(lead));
    }
}
