using Microsoft.EntityFrameworkCore;
using SutoliTees.Common;
using SutoliTees.Data;
using SutoliTees.Domain.Access;

namespace SutoliTees.Domain.Leads;

public sealed class LeadRepository(SutoliTeesDbContext db)
{
    public async Task AddAsync(Lead lead, CancellationToken cancellationToken = default)
    {
        db.Leads.Add(lead);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<Lead> GetVisibleAsync(Guid id, Caller caller, CancellationToken cancellationToken = default) =>
        SingleVisibleAsync(db.Leads.AsNoTracking(), id, caller, cancellationToken);

    /// <summary>The same lookup, tracked, so a change to the lead is written by <see cref="SaveAsync"/>.</summary>
    public Task<Lead> GetVisibleForUpdateAsync(Guid id, Caller caller, CancellationToken cancellationToken = default) =>
        SingleVisibleAsync(db.Leads, id, caller, cancellationToken);

    public Task SaveAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);

    public async Task<PageResult<Lead>> ListVisibleAsync(
        Caller caller,
        PageQuery page,
        CancellationToken cancellationToken = default)
    {
        var visible = db.Leads.AsNoTracking().VisibleTo(db.Employees, caller);

        // Earliest deadline first is a proposal; the default sort is still open under GR-079.
        var items = await visible
            .OrderBy(l => l.Deadline)
            .ThenBy(l => l.Id)
            .Skip(page.Skip)
            .Take(page.Size)
            .ToListAsync(cancellationToken);

        return new PageResult<Lead>(items, page.Page, page.Size, await visible.CountAsync(cancellationToken));
    }

    /// <remarks>
    /// A visible lead always has at least its first row, so no rows means the lead is missing or
    /// outside scope, and both answer the same 404.
    /// </remarks>
    public async Task<IReadOnlyList<OwnershipChange>> GetHistoryAsync(
        Guid id,
        Caller caller,
        CancellationToken cancellationToken = default)
    {
        var history = await db.Leads.AsNoTracking()
            .VisibleTo(db.Employees, caller)
            .Where(l => l.Id == id)
            .SelectMany(l => l.History)
            .OrderBy(h => h.Sequence)
            .ToListAsync(cancellationToken);

        return history.Count > 0 ? history : throw NoSuchLead();
    }

    /// <summary>
    /// The one answer for a lead that is missing, belongs to someone else, or is asked for by
    /// nobody we know, so the three cannot be told apart (ADR 0003).
    /// </summary>
    public static ApiException NoSuchLead() => ApiException.NotFound("id", "not_found", "No such lead.");

    private async Task<Lead> SingleVisibleAsync(
        IQueryable<Lead> leads,
        Guid id,
        Caller caller,
        CancellationToken cancellationToken) =>
        await leads.VisibleTo(db.Employees, caller).SingleOrDefaultAsync(l => l.Id == id, cancellationToken) ?? throw NoSuchLead();
}
