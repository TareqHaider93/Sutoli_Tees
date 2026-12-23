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

    public Task SaveAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);

    /// <summary>Tracked, so the approval is written by <see cref="SaveAsync"/>.</summary>
    public async Task<LeaveRequest> GetVisibleForUpdateAsync(Guid id, Caller caller, CancellationToken cancellationToken = default) =>
        await VisibleTo(db.LeaveRequests, caller).SingleOrDefaultAsync(r => r.Id == id, cancellationToken)
        ?? throw NoSuchRequest();

    /// <summary>
    /// The approval lookup. An approver is by definition not the requester (GR-017), so the
    /// per-user scope of <see cref="GetVisibleForUpdateAsync"/> would hide every request an
    /// approver may act on. The caller is checked for the role before this runs.
    /// </summary>
    public async Task<LeaveRequest> GetForApprovalAsync(Guid id, CancellationToken cancellationToken = default) =>
        await db.LeaveRequests.SingleOrDefaultAsync(r => r.Id == id, cancellationToken) ?? throw NoSuchRequest();

    public async Task<PageResult<LeaveRequest>> ListVisibleAsync(
        Caller caller,
        PageQuery page,
        CancellationToken cancellationToken = default)
    {
        var visible = VisibleTo(db.LeaveRequests.AsNoTracking(), caller);

        // Newest first is the default sort Rakibul ruled on 2026-12-23 (srs.md OQ-30). GR-079 also
        // records a second ruling that leaves the default sort open, so a human may still change it.
        var items = await visible
            .OrderByDescending(r => r.StartDate)
            .ThenBy(r => r.Id)
            .Skip(page.Skip)
            .Take(page.Size)
            .ToListAsync(cancellationToken);

        return new PageResult<LeaveRequest>(items, page.Page, page.Size, await visible.CountAsync(cancellationToken));
    }

    /// <summary>
    /// MR-5: only approved leave makes a person absent, so a pending, refused or cancelled
    /// request covering the date answers false.
    /// </summary>
    public Task<bool> IsAbsentAsync(Guid employeeId, DateOnly date, CancellationToken cancellationToken = default) =>
        db.LeaveRequests.AsNoTracking().AnyAsync(
            r => r.EmployeeId == employeeId
                && r.Status == LeaveStatus.Approved
                && r.StartDate <= date
                && r.EndDate >= date,
            cancellationToken);

    /// <summary>
    /// The one answer for a request that is missing, belongs to someone else, or is asked for by
    /// nobody we know, so the three cannot be told apart (ADR 0003).
    /// </summary>
    public static ApiException NoSuchRequest() =>
        ApiException.NotFound("id", "not_found", "No such leave request.");

    // AC10.6: a leave request belongs to the person who made it, and another person's answers
    // 404. The rule lives here rather than in Domain/Access/ScopeQueries.cs because that file is
    // unit 001's, and this bolt may not edit another owner's file.
    private static IQueryable<LeaveRequest> VisibleTo(IQueryable<LeaveRequest> requests, Caller caller) =>
        requests.Where(r => r.EmployeeId == caller.EmployeeId);
}
