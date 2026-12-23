using System.Globalization;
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
            .RequireAuthorization(RoutePolicies.AllRoles)
            .WithTags("Leave")
            .WithName("CreateLeaveRequest")
            .WithSummary("Requests leave for the caller. Counted in working days; created pending.")
            .Produces<LeaveRequestResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        app.MapPost("/leave-requests/{id:guid}/approve", ApproveAsync)
            .RequireAuthorization(RoutePolicies.OwnerManager)
            .WithTags("Leave")
            .WithName("ApproveLeaveRequest")
            .WithSummary("Approves a pending leave request within the caller's scope. Moves no lead.")
            .Produces<LeaveRequestResponse>(StatusCodes.Status200OK)
            .Produces<ApiErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ApiErrorResponse>(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> CreateAsync(
        CreateLeaveRequest? request,
        CallerResolver callers,
        LeaveRequestRepository leave,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(cancellationToken);

        var start = ParseDate(request?.Start, "start");
        var end = ParseDate(request?.End, "end");
        var leaveRequest = LeaveRequest.Create(caller.EmployeeId, start, end);
        await leave.AddAsync(leaveRequest, cancellationToken);

        return Results.Created($"/leave-requests/{leaveRequest.Id}", LeaveRequestResponse.From(leaveRequest));
    }

    private static async Task<IResult> ApproveAsync(
        Guid id,
        CallerResolver callers,
        LeaveRequestRepository leave,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(cancellationToken);

        // ADR 0013: owner allow; sales manager allow (own team, not their own — the scope branch
        // excludes their own request, answering 404); salesperson and operator deny → 403, which
        // the route's policy already answered before this endpoint ran.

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
}
