using SutoliTees.Domain.Attendance;

namespace SutoliTees.Contracts;

public sealed record AttendanceResponse(
    Guid Id,
    Guid EmployeeId,
    DateTimeOffset CheckedInAt,
    DateTimeOffset? CheckedOutAt,
    string State)
{
    public static AttendanceResponse From(Attendance record) => new(
        record.Id,
        record.EmployeeId,
        record.CheckedInAt,
        record.CheckedOutAt,
        record.State);
}
