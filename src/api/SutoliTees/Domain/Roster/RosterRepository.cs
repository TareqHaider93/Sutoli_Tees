using Microsoft.EntityFrameworkCore;
using SutoliTees.Common;
using SutoliTees.Data;
using SutoliTees.Domain.Shifts;

namespace SutoliTees.Domain.Roster;

public sealed class RosterRepository(SutoliTeesDbContext db)
{
    /// <summary>AC13.1: the two shifts the system knows, and no others.</summary>
    public async Task<IReadOnlyList<Shift>> ListShiftsAsync(CancellationToken cancellationToken = default) =>
        await db.Shifts.AsNoTracking().OrderBy(s => s.StartTime).ToListAsync(cancellationToken);

    public Task<Shift?> FindShiftAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Shifts.AsNoTracking().SingleOrDefaultAsync(s => s.Id == id, cancellationToken);

    /// <summary>
    /// The roster for one week, one page of it. GR-020: every employee may read the whole roster, so
    /// there is no scope filter here. GR-079: every list endpoint is paged.
    /// </summary>
    public async Task<PageResult<RosterEntry>> ListWeekAsync(
        DateOnly weekStart,
        PageQuery page,
        CancellationToken cancellationToken = default)
    {
        var week = db.RosterEntries.AsNoTracking().Where(e => e.WeekStart == weekStart);

        // "Newest first" (srs.md OQ-30) has no meaning inside one week of days, so the page is
        // ordered by day instead. GR-079 records a second ruling that leaves the default sort open,
        // so a human may still choose another order here.
        var items = await week
            .OrderBy(e => e.Weekday)
            .ThenBy(e => e.EmployeeId)
            .ThenBy(e => e.Id)
            .Skip(page.Skip)
            .Take(page.Size)
            .ToListAsync(cancellationToken);

        return new PageResult<RosterEntry>(items, page.Page, page.Size, await week.CountAsync(cancellationToken));
    }

    public async Task AddAsync(RosterEntry entry, CancellationToken cancellationToken = default)
    {
        db.RosterEntries.Add(entry);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>The entries this person already holds on one date, across both shifts (GR-044).</summary>
    public async Task<IReadOnlyList<RosterEntry>> ListForEmployeeOnDateAsync(
        Guid employeeId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var weekStart = RosterWeek.Starting(date);

        return await db.RosterEntries.AsNoTracking()
            .Where(e => e.EmployeeId == employeeId && e.WeekStart == weekStart && e.Weekday == date.DayOfWeek)
            .ToListAsync(cancellationToken);
    }
}
