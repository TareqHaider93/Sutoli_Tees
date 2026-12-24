namespace SutoliTees.Domain.Attendance;

/// <summary>
/// One attendance record: a UTC check-in moment, an optional check-out moment on the same record
/// (AC12.2) and the state. A checked-out person counts as away even mid-shift (AC12.3; MR-5).
/// </summary>
public sealed class Attendance
{
    private Attendance(Guid employeeId, DateTimeOffset checkedInAt, string state)
    {
        EmployeeId = employeeId;
        CheckedInAt = checkedInAt;
        State = state;
    }

    public Guid Id { get; private set; }

    public Guid EmployeeId { get; private set; }

    public DateTimeOffset CheckedInAt { get; private set; }

    // Absent until check-out, which writes it on this same record.
    public DateTimeOffset? CheckedOutAt { get; private set; }

    public string State { get; private set; }

    public static Attendance CheckIn(Guid employeeId, DateTimeOffset now) =>
        new(employeeId, now.ToUniversalTime(), AttendanceStates.CheckedIn);

    /// <summary>The open-record predicate: checked in, not checked out and not out.</summary>
    public bool IsCheckedIn => CheckedOutAt is null && State != AttendanceStates.Out;

    public void CheckOut(DateTimeOffset now)
    {
        CheckedOutAt = now.ToUniversalTime();
        State = AttendanceStates.Out;
    }

    /// <summary>ADR 0016 GR-033: the per-minute job closes a missed check-out — idle and repeated runs do nothing.</summary>
    public void CloseAtShiftEnd()
    {
        if (State == AttendanceStates.Out)
        {
            return;
        }

        State = AttendanceStates.Out;
    }
}
