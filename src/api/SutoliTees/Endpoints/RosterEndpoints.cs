using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leave;
using SutoliTees.Domain.Roster;
using SutoliTees.Domain.Shifts;

namespace SutoliTees.Endpoints;

public static class RosterEndpoints
{
    public static IServiceCollection AddRosterEndpoints(this IServiceCollection services) =>
        services
            .AddScoped<EmployeeRepository>()
            .AddScoped<ShiftRepository>()
            .AddScoped<RosterEntryRepository>()
            .AddScoped<LeaveRequestRepository>()
            .AddScoped<RosterRefusalCheck>()
            .AddScoped<CallerResolver>();

    public static void MapRosterEndpoints(this WebApplication app)
    {
        app.MapGet("/roster", GetWeekAsync)
            .RequireAuthorization()
            .WithTags("Roster")
            .WithName("GetRosterWeek")
            .WithSummary("The roster for one ISO week (Monday–Sunday, Dhaka), narrowed to the caller's scope.")
            .Produces<RosterWeekResponse>(StatusCodes.Status200OK)
            .Produces<ApiErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        app.MapPost("/roster-entries", AddEntryAsync)
            .RequireAuthorization()
            .WithTags("Roster")
            .WithName("AddRosterEntry")
            .WithSummary("Adds a roster entry, refusing approved leave and a second shift on the same day.")
            .Produces<RosterEntryResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ApiErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ApiErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity);
    }

    // ADR 0011: the caller is named by an explicit header until sign-in connects.
    private static async Task<IResult> GetWeekAsync(
        [FromQuery] string? week,
        [FromQuery] int? page,
        [FromQuery] int? size,
        [FromHeader(Name = CallerResolver.Header)] string? employeeId,
        CallerResolver callers,
        RosterEntryRepository entries,
        IClock clock,
        CompanyTimeZone zone,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(employeeId, cancellationToken) ?? throw NoSuchCaller();

        // One "now" for the whole request (ADR 0016 GR-030): the default week and any date judgement
        // read the same instant.
        var todayDhaka = zone.CompanyDate(clock.UtcNow);
        var monday = RosterWeek.ParseMonday(week, todayDhaka);
        var result = await entries.ListVisibleForWeekAsync(caller, monday, PageQuery.From(page, size, null), cancellationToken);

        return Results.Ok(new RosterWeekResponse(
            monday,
            result.Page,
            result.Size,
            result.Total,
            result.Items.Select(RosterEntryResponse.From).ToList()));
    }

    private static async Task<IResult> AddEntryAsync(
        CreateRosterEntry? request,
        [FromHeader(Name = CallerResolver.Header)] string? employeeId,
        CallerResolver callers,
        EmployeeRepository employees,
        ShiftRepository shifts,
        RosterEntryRepository entries,
        RosterRefusalCheck refusals,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(employeeId, cancellationToken) ?? throw NoSuchCaller();

        // ADR 0013: owner allow; sales manager allow; salesperson and operator deny → 403.
        RoleGate.EnsureAllowed(caller, Roles.Owner, Roles.SalesManager);

        var targetEmployeeId = ParseGuid(request?.EmployeeId, "employeeId");
        var shiftId = ParseGuid(request?.ShiftId, "shiftId");
        var day = ParseDay(request?.Day);

        // The person must exist; a missing target answers 404 like the caller lookup.
        _ = await employees.FindAsync(targetEmployeeId, cancellationToken) ?? throw NoSuchEmployee();

        // `shiftId` must be one of the two stored shifts (AC13.1); out_of_range is the contract word.
        if (!await shifts.ExistsAsync(shiftId, cancellationToken))
        {
            throw ApiException.Unprocessable("shiftId", "out_of_range", "The shift must be one of the two stored shifts.");
        }

        // PENDING (ADR 0018 "Left open"; design waiting item 2): whether a manager's roster write
        // for a person outside their team is allowed, and whether it answers 403 or 404, is not
        // ruled. No scope branch is applied to the target here; recorded, not invented.

        await refusals.EnsureMayStoreAsync(targetEmployeeId, day, shiftId, cancellationToken);

        var entry = RosterEntry.Create(targetEmployeeId, day, shiftId);
        await entries.AddAsync(entry, cancellationToken);

        return Results.Created($"/roster-entries/{entry.Id}", RosterEntryResponse.From(entry));
    }

    private static Guid ParseGuid(string? raw, string field)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            throw ApiException.Unprocessable(field, "required", $"The {field} value is required.");
        }

        if (!Guid.TryParse(raw, out var id) || id == Guid.Empty)
        {
            throw ApiException.Unprocessable(field, "out_of_range", $"The {field} must be a Guid.");
        }

        return id;
    }

    private static DateOnly ParseDay(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            throw ApiException.Unprocessable("day", "required", "The day is required.");
        }

        if (!DateOnly.TryParseExact(raw, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day))
        {
            throw ApiException.Unprocessable("day", "out_of_range", "The day must be yyyy-MM-dd.");
        }

        return day;
    }

    private static ApiException NoSuchCaller() => ApiException.NotFound("employeeId", "not_found", "No such employee.");

    private static ApiException NoSuchEmployee() => ApiException.NotFound("employeeId", "not_found", "No such employee.");
}
