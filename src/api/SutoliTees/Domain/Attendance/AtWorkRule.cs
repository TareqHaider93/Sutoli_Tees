using SutoliTees.Common;
using SutoliTees.Domain.Leave;
using SutoliTees.Domain.Roster;

namespace SutoliTees.Domain.Attendance;

/// <summary>
/// The single "at work" decision (requirement 9), read by bolt 004's eligibility query — written
/// once here and never a second time (ADR 0005, ADR 0017; bolt 003 notes).
/// </summary>
/// <remarks>
/// Absence is approved leave only; away is not checked in, or checked in then checked out, even
/// mid-shift (AC12.3, AC12.4; MR-5).
/// </remarks>
public sealed class AtWorkRule(
    RosterEntryRepository entries,
    AttendanceRepository attendance,
    LeaveRequestRepository leave,
    CompanyTimeZone zone)
{
    public async Task<bool> IsAtWorkAsync(Guid employeeId, DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        var dhakaDay = zone.CompanyDate(now);

        var rostered = await entries.HasEntryForRunningShiftAsync(employeeId, dhakaDay, now, cancellationToken);
        if (!rostered)
        {
            return false;
        }

        var checkedIn = await attendance.FindOpenAsync(employeeId, cancellationToken) is not null;
        if (!checkedIn)
        {
            return false;
        }

        return !await leave.HasApprovedLeaveCoveringAsync(employeeId, dhakaDay, cancellationToken);
    }
}
