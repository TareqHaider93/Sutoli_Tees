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
    public static IServiceCollection AddLeaveRequestEndpoints(this IServiceCollection services) =>
        services
            .AddScoped<LeaveRequestRepository>()
            .AddScoped<EmployeeRepository>()
            .AddScoped<CallerResolver>();

    public static void MapLeaveRequestEndpoints(this WebApplication app)
    {
        app.MapPost("/leave-requests", CreateAsync)
            .WithTags("Leave requests")
            .WithName("CreateLeaveRequest")
            .WithSummary("Requests leave for the caller, in the pending state.")
            .Produces<LeaveRequestResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        app.MapGet("/leave-requests", ListAsync)
            .WithTags("Leave requests")
            .WithName("ListLeaveRequests")
            .WithSummary("Lists the caller's own leave requests, paged.")
            .Produces<PageResult<LeaveRequestResponse>>(StatusCodes.Status200OK);

        app.MapPost("/leave-requests/{id:guid}/approve", ApproveAsync)
            .WithTags("Leave requests")
            .WithName("ApproveLeaveRequest")
            .WithSummary("Approves a leave request. The owner or a sales manager may approve; never the requester.")
            .Produces<LeaveRequestResponse>(StatusCodes.Status200OK)
            .Produces<ApiErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ApiErrorResponse>(StatusCodes.Status404NotFound);
    }

    // ADR 0011: the caller is named by an explicit header until sign-in connects, then by the
    // token's employee_id claim. It is trusted as given until then.
    private static async Task<IResult> CreateAsync(
        CreateLeaveRequest? request,
        [FromHeader(Name = CallerResolver.Header)] string? employeeId,
        CallerResolver callers,
        LeaveRequestRepository requests,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(employeeId, cancellationToken)
            ?? throw LeaveRequestRepository.NoSuchRequest();

        var leave = LeaveRequest.Create(caller.EmployeeId, request?.Start, request?.End);
        await requests.AddAsync(leave, cancellationToken);

        return Results.Created($"/leave-requests/{leave.Id}", LeaveRequestResponse.From(leave));
    }

    private static async Task<IResult> ListAsync(
        [FromHeader(Name = CallerResolver.Header)] string? employeeId,
        CallerResolver callers,
        LeaveRequestRepository requests,
        [FromQuery] int? page,
        [FromQuery] int? size,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(employeeId, cancellationToken)
            ?? throw LeaveRequestRepository.NoSuchRequest();

        var result = await requests.ListVisibleAsync(caller, PageQuery.From(page, size, sort: null), cancellationToken);

        return Results.Ok(new PageResult<LeaveRequestResponse>(
            result.Items.Select(LeaveRequestResponse.From).ToList(),
            result.Page,
            result.Size,
            result.Total));
    }

    // GR-017: the `owner` role or the `sales manager` role approves, and a person may never
    // approve their own request — an attempt to do so is refused. GR-012 gives those two roles
    // the action and no others.
    private static async Task<IResult> ApproveAsync(
        Guid id,
        [FromHeader(Name = CallerResolver.Header)] string? employeeId,
        CallerResolver callers,
        EmployeeRepository employees,
        LeaveRequestRepository requests,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(employeeId, cancellationToken)
            ?? throw LeaveRequestRepository.NoSuchRequest();

        var approver = await employees.FindAsync(caller.EmployeeId, cancellationToken)
            ?? throw LeaveRequestRepository.NoSuchRequest();

        // A caller whose role may not approve gets the same 404 as a request that does not
        // exist, so the response does not reveal that one does (ADR 0003).
        if (approver.Role is not (Roles.Owner or Roles.SalesManager))
        {
            throw LeaveRequestRepository.NoSuchRequest();
        }

        var leave = await requests.GetForApprovalAsync(id, cancellationToken);

        // GR-017 refuses self-approval but does not name the status. 403 is §Build item 8's code
        // for a caller whose role is not allowed, and is used here as a proposal, not a decision.
        if (leave.EmployeeId == caller.EmployeeId)
        {
            throw new ApiException(
                StatusCodes.Status403Forbidden,
                "id",
                "self_approval",
                "A person may not approve their own leave request.");
        }

        // GR-040 rules that approving leave reassigns the person's open leads, and that is
        // blocked on GR-037 and GR-053, so nothing is reassigned here yet.
        leave.Approve();
        await requests.SaveAsync(cancellationToken);

        return Results.Ok(LeaveRequestResponse.From(leave));
    }
}
