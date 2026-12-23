namespace SutoliTees.Domain.Attendance;

public sealed class AttendanceRecord
{
    private AttendanceRecord(Guid employeeId, DateTimeOffset checkedInAt)
    {
        EmployeeId = employeeId;
        CheckedInAt = checkedInAt;
    }

    public Guid Id { get; private set; }

    public Guid EmployeeId { get; private set; }

    public DateTimeOffset CheckedInAt { get; private set; }

    /// <summary>Absent until the person checks out; a missed check-out is never closed for them.</summary>
    public DateTimeOffset? CheckedOutAt { get; private set; }

    /// <summary>
    /// MR-5: a checked-out person is away even while their shift is still running, so "at work"
    /// is this flag and nothing else.
    /// </summary>
    public bool IsOpen => CheckedOutAt is null;

    public static AttendanceRecord CheckIn(Guid employeeId, DateTimeOffset now) => new(employeeId, now.ToUniversalTime());

    /// <summary>AC12.2: the moment is stored on the same record that holds the check-in.</summary>
    public void CheckOut(DateTimeOffset now) => CheckedOutAt = now.ToUniversalTime();
}
