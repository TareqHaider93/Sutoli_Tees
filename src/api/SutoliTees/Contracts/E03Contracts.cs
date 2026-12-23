using SutoliTees.Common;
using SutoliTees.Domain.Attendance;
using SutoliTees.Domain.Leave;
using SutoliTees.Domain.Roster;
using SutoliTees.Domain.Shifts;

namespace SutoliTees.Contracts;

/// <summary>The body of <c>POST /leave-requests</c>. Both dates are the requester's own.</summary>
public sealed record CreateLeaveRequest(DateOnly? Start, DateOnly? End);

public sealed record LeaveRequestResponse(
    Guid Id,
    Guid EmployeeId,
    DateOnly Start,
    DateOnly End,
    int WorkingDays,
    string Status)
{
    public static LeaveRequestResponse From(LeaveRequest request) => new(
        request.Id,
        request.EmployeeId,
        request.StartDate,
        request.EndDate,
        request.WorkingDayCount,
        request.Status);
}

/// <summary>The body of <c>POST /roster-entries</c>.</summary>
public sealed record CreateRosterEntryRequest(Guid EmployeeId, Guid ShiftId, DateOnly? Date);

public sealed record ShiftResponse(Guid Id, string Name, TimeOnly StartTime, TimeOnly EndTime)
{
    public static ShiftResponse From(Shift shift) => new(shift.Id, shift.Name, shift.StartTime, shift.EndTime);
}

public sealed record RosterEntryResponse(
    Guid Id,
    Guid EmployeeId,
    Guid ShiftId,
    DayOfWeek Weekday,
    DateOnly WeekStart,
    DateOnly Date)
{
    public static RosterEntryResponse From(RosterEntry entry) => new(
        entry.Id,
        entry.EmployeeId,
        entry.ShiftId,
        entry.Weekday,
        entry.WeekStart,
        entry.Date);
}

/// <summary>
/// The body of <c>GET /roster?week=</c>: the week, the entries it holds, and the shifts they
/// name. The shifts are here because the brief names no endpoint that reads them, and AC13.1
/// asks for exactly the two shifts to be readable. The entries are a page, because GR-079 rules
/// that every list endpoint is paged.
/// </summary>
public sealed record RosterWeekResponse(
    DateOnly WeekStart,
    IReadOnlyList<ShiftResponse> Shifts,
    PageResult<RosterEntryResponse> Entries);

public sealed record AttendanceResponse(
    Guid Id,
    Guid EmployeeId,
    DateTimeOffset CheckedInAt,
    DateTimeOffset? CheckedOutAt)
{
    public static AttendanceResponse From(AttendanceRecord record) => new(
        record.Id,
        record.EmployeeId,
        record.CheckedInAt,
        record.CheckedOutAt);
}
