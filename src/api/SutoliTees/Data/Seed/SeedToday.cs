using Microsoft.EntityFrameworkCore;
using SutoliTees.Auth;
using SutoliTees.Domain.Attendance;
using SutoliTees.Domain.Leave;
using SutoliTees.Domain.Roster;
using SutoliTees.Domain.Shifts;

namespace SutoliTees.Data.Seed;

/// <summary>
/// The demo's week: Sunday–Thursday roster for the six operators (three per shift) and the
/// salespeople, one approved leave for a senior salesperson (Salma), and open check-ins for the
/// at-work salespeople at seed time (ADR 0025). Every step checks before inserting.
/// </summary>
public sealed partial class Seeder
{
    private async Task SeedTodayAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var todayDhaka = zone.CompanyDate(now);
        var monday = RosterWeek.MondayOf(todayDhaka);
        var workingDays = Enumerable.Range(0, 7)
            .Select(offset => monday.AddDays(offset))
            .Where(WorkingDayCalendar.IsWorkingDay)
            .ToList();

        // Six operators, three per shift, every working day of the current Dhaka week.
        var operatorIds = await db.Employees.AsNoTracking()
            .Where(e => e.Role == Roles.Operator)
            .OrderBy(e => e.Login)
            .Select(e => e.Id)
            .ToListAsync(cancellationToken);

        for (var index = 0; index < operatorIds.Count; index++)
        {
            var shiftId = index % 2 == 0 ? FirstShiftId : SecondShiftId;
            foreach (var day in workingDays)
            {
                await EnsureRosterEntryAsync(operatorIds[index], day, shiftId, cancellationToken);
            }
        }

        // The ineligible senior skipped: Salma has approved leave covering today and no check-in.
        var salma = await db.Employees.AsNoTracking().SingleAsync(e => e.Login == SalmaEmail, cancellationToken);
        var hasLeave = await db.LeaveRequests.AsNoTracking().AnyAsync(
            l => l.EmployeeId == salma.Id
                && l.Status == LeaveStatus.Approved
                && l.StartDate <= todayDhaka
                && l.EndDate >= todayDhaka,
            cancellationToken);
        if (!hasLeave)
        {
            var leave = LeaveRequest.Create(salma.Id, todayDhaka, todayDhaka);
            leave.Approve();
            db.LeaveRequests.Add(leave);
            await db.SaveChangesAsync(cancellationToken);
        }

        // The shift running at seed time, if any: the salespeople are rostered for the week and,
        // when a shift is running, checked in so assignment has eligible candidates.
        var shifts = await db.Shifts.AsNoTracking().ToListAsync(cancellationToken);
        var running = WorkingDayCalendar.IsWorkingDay(todayDhaka)
            ? shifts.FirstOrDefault(s => s.RunsAt(todayDhaka, now))
            : null;
        var salesShiftId = running?.Id ?? FirstShiftId;

        var salespersonIds = await db.Employees.AsNoTracking()
            .Where(e => e.Role == Roles.Salesperson && e.Login != SalmaEmail)
            .OrderBy(e => e.Login)
            .Select(e => e.Id)
            .ToListAsync(cancellationToken);

        foreach (var salespersonId in salespersonIds)
        {
            foreach (var day in workingDays)
            {
                await EnsureRosterEntryAsync(salespersonId, day, salesShiftId, cancellationToken);
            }

            if (running is null)
            {
                continue;
            }

            var checkedIn = await db.Attendance.AsNoTracking().AnyAsync(
                a => a.EmployeeId == salespersonId && a.CheckedOutAt == null && a.State != AttendanceStates.Out,
                cancellationToken);
            if (!checkedIn)
            {
                db.Attendance.Add(Attendance.CheckIn(salespersonId, now));
                await db.SaveChangesAsync(cancellationToken);
            }
        }
    }

    private async Task EnsureRosterEntryAsync(Guid employeeId, DateOnly day, Guid shiftId, CancellationToken cancellationToken)
    {
        if (await db.RosterEntries.AsNoTracking().AnyAsync(r => r.EmployeeId == employeeId && r.Day == day, cancellationToken))
        {
            return;
        }

        db.RosterEntries.Add(RosterEntry.Create(employeeId, day, shiftId));
        await db.SaveChangesAsync(cancellationToken);
    }
}
