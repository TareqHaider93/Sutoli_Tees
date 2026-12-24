using Microsoft.EntityFrameworkCore;
using SutoliTees.Common;
using SutoliTees.Data;
using SutoliTees.Domain.Access;

namespace SutoliTees.Domain.Roster;

public sealed class RosterEntryRepository(SutoliTeesDbContext db)
{
    public async Task AddAsync(RosterEntry entry, CancellationToken cancellationToken = default)
    {
        db.RosterEntries.Add(entry);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Any entry for this person on this day, whatever the shift (ADR 0017 GR-044).</summary>
    public Task<bool> ExistsForAsync(Guid employeeId, DateOnly day, CancellationToken cancellationToken = default) =>
        db.RosterEntries.AsNoTracking().AnyAsync(
            r => r.EmployeeId == employeeId && r.Day == day,
            cancellationToken);

    public Task<bool> HasIdenticalAsync(
        Guid employeeId,
        DateOnly day,
        Guid shiftId,
        CancellationToken cancellationToken = default) =>
        db.RosterEntries.AsNoTracking().AnyAsync(
            r => r.EmployeeId == employeeId && r.Day == day && r.ShiftId == shiftId,
            cancellationToken);

    /// <summary>
    /// The entries of the ISO week Monday–Sunday, narrowed by the scope branch in the data-access
    /// layer (ADR 0012, ADR 0013 GR-020), with the person's name; not paged (ADR 0025). Ordered
    /// by day, then by shift start, then by employee id.
    /// </summary>
    public async Task<List<RosterEntryWithName>> ListVisibleForWeekAsync(
        Caller caller,
        DateOnly weekMonday,
        CancellationToken cancellationToken = default)
    {
        var weekEnd = weekMonday.AddDays(6);
        var visible = db.RosterEntries.AsNoTracking()
            .VisibleTo(db.Employees, caller)
            .Where(r => r.Day >= weekMonday && r.Day <= weekEnd)
            .Join(db.Shifts, r => r.ShiftId, s => s.Id, (r, s) => new { Entry = r, s.StartAt })
            .Join(db.Employees, x => x.Entry.EmployeeId, e => e.Id, (x, e) => new { x.Entry, x.StartAt, EmployeeName = e.Name });

        return await visible
            .OrderBy(x => x.Entry.Day)
            .ThenBy(x => x.StartAt)
            .ThenBy(x => x.Entry.EmployeeId)
            .Select(x => new RosterEntryWithName(x.Entry.Day, x.Entry.EmployeeId, x.EmployeeName, x.Entry.ShiftId))
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Whether a roster entry for this Dhaka date names a shift whose UTC interval contains the
    /// moment of the call (ADR 0018 GR-034).
    /// </summary>
    /// <remarks>
    /// PENDING (design waiting item 1; ADR 0017 "Left open"): at exactly 16:00 Dhaka the interval
    /// boundary is not ruled. The half-open shape — start &lt;= now &lt; end — is the design's
    /// proposal, not a ruling.
    /// </remarks>
    public async Task<bool> HasEntryForRunningShiftAsync(
        Guid employeeId,
        DateOnly dhakaDay,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default)
    {
        var shifts = await db.RosterEntries.AsNoTracking()
            .Where(r => r.EmployeeId == employeeId && r.Day == dhakaDay)
            .Join(db.Shifts, r => r.ShiftId, s => s.Id, (r, s) => s)
            .ToListAsync(cancellationToken);

        // The shift's stored UTC instants are its time of day; the interval is placed on the
        // Dhaka date asked for (a stored 2026-01-01 04:00Z shift runs 04:00Z-10:00Z on any date).
        return shifts.Any(s => s.RunsAt(dhakaDay, nowUtc));
    }
}
