using Microsoft.AspNetCore.Mvc;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Attendance;

namespace SutoliTees.Endpoints;

public static class AttendanceEndpoints
{
    public static IServiceCollection AddAttendanceEndpoints(this IServiceCollection services) =>
        services
            .AddScoped<AttendanceRepository>()
            .AddScoped<CallerResolver>();

    public static void MapAttendanceEndpoints(this WebApplication app)
    {
        app.MapPost("/attendance/check-in", CheckInAsync)
            .WithTags("Attendance")
            .WithName("CheckIn")
            .WithSummary("Records the caller's check-in. A second check-in while already checked in is refused.")
            .Produces<AttendanceResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorResponse>(StatusCodes.Status409Conflict);

        app.MapPost("/attendance/check-out", CheckOutAsync)
            .WithTags("Attendance")
            .WithName("CheckOut")
            .WithSummary("Records the caller's check-out on the open attendance record.")
            .Produces<AttendanceResponse>(StatusCodes.Status200OK)
            .Produces<ApiErrorResponse>(StatusCodes.Status409Conflict);
    }

    // ADR 0011: the caller is named by an explicit header until sign-in connects.
    private static async Task<IResult> CheckInAsync(
        [FromHeader(Name = CallerResolver.Header)] string? employeeId,
        CallerResolver callers,
        AttendanceRepository attendance,
        IClock clock,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(employeeId, cancellationToken)
            ?? throw AttendanceRepository.NoSuchAttendance();

        // GR-052: a second check-in while already checked in answers 409, and nothing is stored.
        if (await attendance.FindOpenAsync(caller.EmployeeId, cancellationToken) is not null)
        {
            throw ApiException.Conflict("attendance", "already_checked_in", "The employee is already checked in.");
        }

        // GR-034: a check-in needs no roster entry and no shift boundary. The release of a
        // waiting lead belongs to unit 004's ILeadAssignmentService, which does not exist yet, so
        // this handler stores the attendance row and stops.
        var record = AttendanceRecord.CheckIn(caller.EmployeeId, clock.UtcNow);
        await attendance.AddAsync(record, cancellationToken);

        return Results.Created($"/attendance/{record.Id}", AttendanceResponse.From(record));
    }

    private static async Task<IResult> CheckOutAsync(
        [FromHeader(Name = CallerResolver.Header)] string? employeeId,
        CallerResolver callers,
        AttendanceRepository attendance,
        IClock clock,
        CancellationToken cancellationToken)
    {
        var caller = await callers.ResolveAsync(employeeId, cancellationToken)
            ?? throw AttendanceRepository.NoSuchAttendance();

        // What a check-out with no open check-in answers is not ruled; 409 is the module rules'
        // conflict code and is used here as a proposal, not a decision.
        var record = await attendance.FindOpenAsync(caller.EmployeeId, cancellationToken)
            ?? throw ApiException.Conflict("attendance", "not_checked_in", "The employee is not checked in.");

        record.CheckOut(clock.UtcNow);
        await attendance.SaveAsync(cancellationToken);

        return Results.Ok(AttendanceResponse.From(record));
    }
}
