using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Assignment;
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
        app.MapPost("/leads", CreateAsync)
            .RequireAuthorization(RoutePolicies.OwnerManagerSalesperson)
            .WithTags("Leads")
            .WithName("CreateLead")
            .WithSummary("Stores a lead and assigns it to the best eligible salesperson; 201 whether assigned or waiting.")
            .Produces<LeadResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ApiErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        app.MapGet("/leads", ListAsync)
            .RequireAuthorization(RoutePolicies.OwnerManagerSalesperson)
            .WithTags("Leads")
            .WithName("ListLeads")
            .WithSummary("The caller's visible leads, paged: optional stage, customer-name search, sort (deadline or quantity) and id filters.")
            .Produces<PageResult<LeadResponse>>(StatusCodes.Status200OK)
            .Produces<ApiErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity);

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

    private static async Task<IResult> CreateAsync(
        CreateLeadRequest? request,
        CallerResolver callers,
        ILeadAssignmentService assignment,
        LeadRepository leads,
        IClock clock,
        CancellationToken cancellationToken)
    {
        // Order of checks (design pass 2, pass 5): caller identity, then the role check (403, the
        // route's policy), then input (422), then the assignment.
        var caller = await callers.ResolveAsync(cancellationToken);

        var deadline = ParseDeadline(request?.Deadline);
        var draft = new LeadDraft(
            request?.CustomerName,
            request?.Quantity,
            request?.Sizes,
            request?.Colours,
            deadline);

        var lead = await assignment.CreateAndAssignAsync(draft, clock.UtcNow, cancellationToken);
        var response = await leads.ForLeadAsync(lead, cancellationToken);

        return Results.Created($"/leads/{response.Id}", response);
    }

    private static async Task<IResult> ListAsync(
        [FromQuery] int? page,
        [FromQuery] int? size,
        [FromQuery] string? stage,
        [FromQuery] string? search,
        [FromQuery] string? sort,
        [FromQuery] string? id,
        CallerResolver callers,
        LeadRepository leads,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(cancellationToken);

        Guid? wanted = null;
        if (!string.IsNullOrWhiteSpace(id))
        {
            if (!Guid.TryParse(id, out var parsed) || parsed == Guid.Empty)
            {
                throw ApiException.Unprocessable("id", "out_of_range", "The id must be a Guid.");
            }

            wanted = parsed;
        }

        var result = await leads.ListAsync(
            caller,
            PageQuery.From(page, size, sort),
            stage,
            search,
            wanted,
            cancellationToken);

        return Results.Ok(result);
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

        return Results.Ok(await leads.GetResponseAsync(id, caller, cancellationToken));
    }

    private static DateOnly? ParseDeadline(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        if (!DateOnly.TryParseExact(raw, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var deadline))
        {
            throw ApiException.Unprocessable("deadline", "out_of_range", "The deadline must be yyyy-MM-dd.");
        }

        return deadline;
    }
}
