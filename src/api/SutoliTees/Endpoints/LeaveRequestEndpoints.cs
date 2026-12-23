using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leave;

namespace SutoliTees.Endpoints;

public static class LeaveRequestEndpoints
{
    private const string DateFormat = "yyyy-MM-dd";

    public static IServiceCollection AddLeaveRequestEndpoints(this IServiceCollection services) =>
        services
            .AddScoped<EmployeeRepository>()
            .AddScoped<LeaveRequestRepository>()
            .AddScoped<CallerResolver>();

    public static void MapLeaveRequestEndpoints(this WebApplication app)
    {
        app.MapPost("/leave-requests", CreateAsync)
            .RequireAuthorization()
            .WithTags("Leave")
            .WithName("CreateLeaveRequest")
            .WithSummary("Requests leave for the caller. Counted in working days; created pending.")
            .Produces<LeaveRequestResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        app.MapPost("/leave-requests/{id:guid}/approve", ApproveAsync)
            .RequireAuthorization()
            .WithTags("Leave")
            .WithName("ApproveLeaveRequest")
            .WithSummary("Approves a pending leave request within the caller's scope. Moves no lead.")
            .Produces<LeaveRequestResponse>(StatusCodes.Status200OK)
            .Produces<ApiErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ApiErrorResponse>(StatusCodes.Status404NotFound);
    }

    // ADR 0011: the caller is named by an explicit header until sign-in connects.
    private static async Task<IResult> CreateAsync(
        CreateLeaveRequest? request,
        [FromHeader(Name = CallerResolver.Header)] string? employeeId,
        CallerResolver callers,
        LeaveRequestRepository leave,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(employeeId, cancellationToken) ?? throw NoSuchCaller();

        var start = ParseDate(request?.Start, "start");
        var end = ParseDate(request?.End, "end");
        var leaveRequest = LeaveRequest.Create(caller.EmployeeId, start, end);
        await leave.AddAsync(leaveRequest, cancellationToken);

        return Results.Created($"/leave-requests/{leaveRequest.Id}", LeaveRequestResponse.From(leaveRequest));
    }

    private static async Task<IResult> ApproveAsync(
        Guid id,
        [FromHeader(Name = CallerResolver.Header)] string? employeeId,
        CallerResolver callers,
        LeaveRequestRepository leave,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(employeeId, cancellationToken) ?? throw NoSuchCaller();

        // ADR 0013: owner allow; sales manager allow (own team, not their own — the scope branch
        // excludes their own request, answering 404); salesperson and operator deny → 403.
        RoleGate.EnsureAllowed(caller, Roles.Owner, Roles.SalesManager);

        var request = await leave.GetVisibleForUpdateAsync(id, caller, cancellationToken);
        request.Approve();
        await leave.SaveAsync(cancellationToken);

        return Results.Ok(LeaveRequestResponse.From(request));
    }

    private static DateOnly? ParseDate(string? raw, string field)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            throw ApiException.Unprocessable(field, "required", $"The {field} date is required.");
        }

        // The week/leave dates are yyyy-MM-dd Dhaka calendar dates (ADR 0016 GR-030).
        if (!DateOnly.TryParseExact(raw, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            throw ApiException.Unprocessable(field, "out_of_range", $"The {field} date must be yyyy-MM-dd.");
        }

        return date;
    }

    private static ApiException NoSuchCaller() => ApiException.NotFound("employeeId", "not_found", "No such employee.");
}
