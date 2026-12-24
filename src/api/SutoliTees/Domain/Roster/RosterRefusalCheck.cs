using SutoliTees.Common;
using SutoliTees.Domain.Leave;

namespace SutoliTees.Domain.Roster;

/// <summary>
/// The two refusals and the duplicate check, evaluated before any write so a refused entry stores
/// nothing (AC13.5, AC14.2; ADR 0018 GR-045, GR-052).
/// </summary>
public sealed class RosterRefusalCheck(LeaveRequestRepository leave, RosterEntryRepository entries)
{
    public async Task EnsureMayStoreAsync(
        Guid employeeId,
        DateOnly day,
        Guid shiftId,
        CancellationToken cancellationToken = default)
    {
        // Refusal 1: approved leave covering that day (AC13.3). Pending, refused or cancelled never
        // refuse the entry (AC13.4).
        if (await leave.HasApprovedLeaveCoveringAsync(employeeId, day, cancellationToken))
        {
            throw ApiException.Unprocessable(
                "employeeId",
                "on_approved_leave",
                "This person is on approved leave that day.");
        }

        // A resubmission of an identical stored entry is a duplicate — 409 (ADR 0018 GR-052), not
        // the one-shift-per-day refusal below.
        if (await entries.HasIdenticalAsync(employeeId, day, shiftId, cancellationToken))
        {
            throw ApiException.Conflict("employeeId", "conflict", "This roster entry is already stored.");
        }

        // Refusal 2: one shift per person per day, whatever the shift (AC14.1; ADR 0017 GR-044).
        if (await entries.ExistsForAsync(employeeId, day, cancellationToken))
        {
            throw ApiException.Unprocessable(
                "employeeId",
                "already_rostered_that_day",
                "This person is already rostered that day.");
        }
    }
}
