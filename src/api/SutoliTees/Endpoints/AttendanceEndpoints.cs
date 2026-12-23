using Microsoft.AspNetCore.Mvc;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Attendance;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Roster;

namespace SutoliTees.Endpoints;

public static class AttendanceEndpoints
{
    public static IServiceCollection AddAttendanceEndpoints(this IServiceCollection services) =>
        services
            .AddScoped<EmployeeRepository>()
            .AddScoped<AttendanceRepository>()
            .AddScoped<RosterEntryRepository>()
            .AddScoped<CallerResolver>();

    public static void MapAttendanceEndpoints(this WebApplication app)
    {
        app.MapPost("/attendance/check-in", CheckInAsync)
            .RequireAuthorization()
            .WithTags("Attendance")
            .WithName("CheckIn")
            .WithSummary("Checks the caller in. Requires a roster entry for a running shift.")
            .Produces<AttendanceResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ApiErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        app.MapPost("/attendance/check-out", CheckOutAsync)
            .RequireAuthorization()
            .WithTags("Attendance")
            .WithName("CheckOut")
            .WithSummary("Checks the caller out, writing the check-out moment and state `out` on the same record.")
            .Produces<AttendanceResponse>(StatusCodes.Status200OK)
            .Produces<ApiErrorResponse>(StatusCodes.Status404NotFound);
    }

    // ADR 0011: the caller is named by an explicit header until sign-in connects.
    private static async Task<IResult> CheckInAsync(
        [FromHeader(Name = CallerResolver.Header)] string? employeeId,
        CallerResolver callers,
        AttendanceRepository attendance,
        RosterEntryRepository roster,
        IClock clock,
        CompanyTimeZone zone,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(employeeId, cancellationToken) ?? throw NoSuchCaller();

        var now = clock.UtcNow;

        // ADR 0018 GR-052: a second check-in while already checked in is 409 and stores no second record.
        if (await attendance.FindOpenAsync(caller.EmployeeId, cancellationToken) is not null)
        {
            throw ApiException.Conflict("employeeId", "conflict", "You are already checked in.");
        }

        // ADR 0018 GR-034: a roster entry for the caller on today's Dhaka date, for a shift whose
        // UTC interval contains now. Without it: 422 not_rostered_now.
        var dhakaDay = zone.CompanyDate(now);
        if (!await roster.HasEntryForRunningShiftAsync(caller.EmployeeId, dhakaDay, now, cancellationToken))
        {
            throw ApiException.Unprocessable("employeeId", "not_rostered_now", "You are not rostered for a shift that is running now.");
        }

        var record = Attendance.CheckIn(caller.EmployeeId, now);
        await attendance.AddAsync(record, cancellationToken);

        // Seam to bolt 004 (docs/work-distribution.md §2a; ADR 0017 GR-050/GR-051): release the
        // waiting leads inside the same SERIALIZABLE assignment transaction — this bolt writes no
        // assignment rule. Left for bolt 004's ILeadAssignmentService to be called here.

        return Results.Created($"/attendance/{record.Id}", AttendanceResponse.From(record));
    }

    private static async Task<IResult> CheckOutAsync(
        [FromHeader(Name = CallerResolver.Header)] string? employeeId,
        CallerResolver callers,
        AttendanceRepository attendance,
        IClock clock,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(employeeId, cancellationToken) ?? throw NoSuchCaller();

        // PENDING (design waiting item 6): what check-out answers when the caller has no open record
        // is not ruled. A 404 is the not-found answer used elsewhere.
        var record = await attendance.FindOpenAsync(caller.EmployeeId, cancellationToken)
            ?? throw ApiException.NotFound("attendance", "not_found", "No open attendance record.");

        record.CheckOut(clock.UtcNow);
        await attendance.SaveAsync(cancellationToken);

        return Results.Ok(AttendanceResponse.From(record));
    }

    private static ApiException NoSuchCaller() => ApiException.NotFound("employeeId", "not_found", "No such employee.");
}
