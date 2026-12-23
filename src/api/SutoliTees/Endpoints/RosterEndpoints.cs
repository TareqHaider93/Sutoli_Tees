using Microsoft.AspNetCore.Mvc;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leave;
using SutoliTees.Domain.Roster;

namespace SutoliTees.Endpoints;

public static class RosterEndpoints
{
    public static IServiceCollection AddRosterEndpoints(this IServiceCollection services) =>
        services
            .AddScoped<RosterRepository>()
            .AddScoped<LeaveRequestRepository>()
            .AddScoped<EmployeeRepository>();

    public static void MapRosterEndpoints(this WebApplication app)
    {
        app.MapGet("/roster", ReadWeekAsync)
            .WithTags("Roster")
            .WithName("ReadRosterWeek")
            .WithSummary("Reads who works which day and which shift for one Sunday–Thursday week, one page of entries.")
            .Produces<RosterWeekResponse>(StatusCodes.Status200OK)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        app.MapPost("/roster-entries", AddEntryAsync)
            .WithTags("Roster")
            .WithName("AddRosterEntry")
            .WithSummary("Adds a roster entry, refusing a person on approved leave and a person already in a shift that day.")
            .Produces<RosterEntryResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity);
    }

    // GR-020: the whole roster is readable by every employee, so no caller is resolved here.
    // GR-030: week=YYYY-MM-DD, any date inside the Sunday–Thursday week it names; omitted, it
    // defaults to the current Dhaka week.
    private static async Task<IResult> ReadWeekAsync(
        [FromQuery] string? week,
        [FromQuery] int? page,
        [FromQuery] int? size,
        RosterRepository roster,
        CompanyTimeZone company,
        IClock clock,
        CancellationToken cancellationToken)
    {
        var weekStart = RosterWeek.Starting(ParseWeek(week, company.CompanyDate(clock.UtcNow)));

        var shifts = await roster.ListShiftsAsync(cancellationToken);
        var entries = await roster.ListWeekAsync(weekStart, PageQuery.From(page, size, sort: null), cancellationToken);

        return Results.Ok(new RosterWeekResponse(
            weekStart,
            shifts.Select(ShiftResponse.From).ToList(),
            new PageResult<RosterEntryResponse>(
                entries.Items.Select(RosterEntryResponse.From).ToList(),
                entries.Page,
                entries.Size,
                entries.Total)));
    }

    // GR-020 and GR-012 rule that writing a roster entry stays with the sales manager and owner
    // roles, and that rule is not enforced here: no ruling names the status for a role that may not
    // write, and ADR 0011 defers the role-to-action checks to the commit that connects sign-in.
    private static async Task<IResult> AddEntryAsync(
        CreateRosterEntryRequest? request,
        RosterRepository roster,
        LeaveRequestRepository leave,
        EmployeeRepository employees,
        CancellationToken cancellationToken)
    {
        if (request is null || request.EmployeeId == Guid.Empty)
        {
            throw ApiException.Unprocessable("employeeId", "required", "An employee is required.");
        }

        // An employee that does not exist is invalid input, not a failed foreign key: the entry is
        // refused here so the answer names the field instead of reaching the database.
        if (await employees.FindAsync(request.EmployeeId, cancellationToken) is null)
        {
            throw ApiException.Unprocessable("employeeId", "not_found", "No such employee.");
        }

        if (request.ShiftId == Guid.Empty)
        {
            throw ApiException.Unprocessable("shiftId", "required", "A shift is required.");
        }

        if (await roster.FindShiftAsync(request.ShiftId, cancellationToken) is null)
        {
            throw ApiException.Unprocessable("shiftId", "not_found", "No such shift.");
        }

        var entry = RosterEntry.Create(request.EmployeeId, request.ShiftId, request.Date);

        // GR-045: 409 when the person is on approved leave covering the day. Only approved leave
        // makes a person absent, so a pending, refused or cancelled request does not refuse here.
        if (await leave.IsAbsentAsync(request.EmployeeId, entry.Date, cancellationToken))
        {
            throw ApiException.Conflict("employeeId", "on_approved_leave", "The person is on approved leave that day.");
        }

        var existing = await roster.ListForEmployeeOnDateAsync(request.EmployeeId, entry.Date, cancellationToken);

        // GR-052: a second identical roster entry answers 422.
        if (existing.Any(e => e.ShiftId == request.ShiftId))
        {
            throw ApiException.Unprocessable("shiftId", "duplicate_entry", "That entry already exists for this person.");
        }

        // GR-044 and GR-045: the same person in both shifts on the same calendar date is refused
        // with 422.
        if (existing.Count > 0)
        {
            throw ApiException.Unprocessable("shiftId", "already_rostered", "The person is already in a shift that day.");
        }

        await roster.AddAsync(entry, cancellationToken);

        return Results.Created($"/roster-entries/{entry.Id}", RosterEntryResponse.From(entry));
    }

    private static DateOnly ParseWeek(string? week, DateOnly today)
    {
        if (string.IsNullOrWhiteSpace(week))
        {
            return today;
        }

        if (!DateOnly.TryParseExact(week, "yyyy-MM-dd", out var anyDateInWeek))
        {
            throw ApiException.Unprocessable("week", "bad_format", "The week is written as YYYY-MM-DD.");
        }

        return anyDateInWeek;
    }
}
