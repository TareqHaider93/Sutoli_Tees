using Microsoft.EntityFrameworkCore;
using SutoliTees.Data;

namespace SutoliTees.Domain.Attendance;

public sealed class AttendanceRepository(SutoliTeesDbContext db)
{
    public async Task AddAsync(Attendance record, CancellationToken cancellationToken = default)
    {
        db.Attendance.Add(record);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>The caller's open record: not checked out and not out. Tracked, so a change is saved.</summary>
    public Task<Attendance?> FindOpenAsync(Guid employeeId, CancellationToken cancellationToken = default) =>
        db.Attendance
            .Where(a => a.EmployeeId == employeeId && a.CheckedOutAt == null && a.State != AttendanceStates.Out)
            .OrderByDescending(a => a.CheckedInAt)
            .FirstOrDefaultAsync(cancellationToken);

    public Task SaveAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);

    /// <summary>
    /// The repository write the per-minute job calls to close a missed check-out at shift end
    /// (ADR 0016 GR-033; ADR 0022 GR-009). Idempotent: a record already out is not written again.
    /// </summary>
    public async Task CloseAtShiftEndAsync(Attendance record, CancellationToken cancellationToken = default)
    {
        if (record.State == AttendanceStates.Out)
        {
            return;
        }

        record.CloseAtShiftEnd();
        await db.SaveChangesAsync(cancellationToken);
    }
}
