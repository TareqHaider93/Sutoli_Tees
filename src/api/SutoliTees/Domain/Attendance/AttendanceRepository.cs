using Microsoft.EntityFrameworkCore;
using SutoliTees.Common;
using SutoliTees.Data;

namespace SutoliTees.Domain.Attendance;

public sealed class AttendanceRepository(SutoliTeesDbContext db)
{
    public async Task AddAsync(AttendanceRecord record, CancellationToken cancellationToken = default)
    {
        db.Set<AttendanceRecord>().Add(record);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task SaveAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);

    /// <summary>The open record for this person, or null when they are not checked in.</summary>
    public Task<AttendanceRecord?> FindOpenAsync(Guid employeeId, CancellationToken cancellationToken = default) =>
        db.Set<AttendanceRecord>()
            .SingleOrDefaultAsync(a => a.EmployeeId == employeeId && a.CheckedOutAt == null, cancellationToken);

    /// <summary>
    /// The one answer for a record that is missing, belongs to someone else, or is asked for by
    /// nobody we know, so the three cannot be told apart (ADR 0003). AC12.6 asks for another
    /// person's record to answer this, and the brief names no endpoint that reads one by id, so
    /// the rule is reachable today only through the two routes below — a caller with no open
    /// record of their own, or a caller whose check-out finds none.
    /// </summary>
    public static ApiException NoSuchAttendance() =>
        ApiException.NotFound("id", "not_found", "No such attendance record.");
}
