using Microsoft.EntityFrameworkCore;
using SutoliTees.Common;
using SutoliTees.Data;
using SutoliTees.Domain.Access;

namespace SutoliTees.Domain.Leave;

public sealed class LeaveRequestRepository(SutoliTeesDbContext db)
{
    public async Task AddAsync(LeaveRequest request, CancellationToken cancellationToken = default)
    {
        db.LeaveRequests.Add(request);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// The request when it is inside the caller's scope (ADR 0012); a missing request and one out
    /// of scope are the same 404 (ADR 0018 GR-015). Tracked, so <see cref="SaveAsync"/> writes the
    /// approval.
    /// </summary>
    public async Task<LeaveRequest> GetVisibleForUpdateAsync(
        Guid id,
        Caller caller,
        CancellationToken cancellationToken = default) =>
        await db.LeaveRequests.VisibleTo(db.Employees, caller).SingleOrDefaultAsync(l => l.Id == id, cancellationToken)
            ?? throw NoSuchRequest();

    public Task SaveAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);

    /// <summary>Only approved leave makes a person absent (MR-5; AC11.3–AC11.6).</summary>
    public Task<bool> HasApprovedLeaveCoveringAsync(
        Guid employeeId,
        DateOnly day,
        CancellationToken cancellationToken = default) =>
        db.LeaveRequests.AsNoTracking().AnyAsync(
            l => l.EmployeeId == employeeId
                && l.Status == LeaveStatus.Approved
                && l.StartDate <= day
                && l.EndDate >= day,
            cancellationToken);

    public static ApiException NoSuchRequest() => ApiException.NotFound("id", "not_found", "No such leave request.");
}
