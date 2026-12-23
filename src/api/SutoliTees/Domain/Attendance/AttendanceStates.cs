namespace SutoliTees.Domain.Attendance;

/// <summary>
/// The attendance state words the sources name: <c>out</c> is written by check-out and by the
/// per-minute job at shift end (ADR 0016 GR-033).
/// </summary>
public static class AttendanceStates
{
    public const string Out = "out";

    // PENDING (design waiting item 4): the literal spelling of the checked-in state is not ruled;
    // "Checked in" is transcribed from uml.md §3. Until ruled, the checked-in predicate reads
    // checked_out_at IS NULL AND state <> 'out' and never compares against this literal.
    public const string CheckedIn = "Checked in";
}
