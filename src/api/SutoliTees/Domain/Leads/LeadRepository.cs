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

    /// <remarks>
    /// A missing lead and another person's lead are the same empty result, and this is the one
    /// place that turns it into the 404, so the two answers cannot differ (ADR 0003).
    /// </remarks>
    public async Task<Lead> GetVisibleAsync(Guid id, Caller caller, CancellationToken cancellationToken = default) =>
        await db.Leads.AsNoTracking().VisibleTo(caller).SingleOrDefaultAsync(l => l.Id == id, cancellationToken)
        ?? throw ApiException.NotFound("id", "not_found", "No such lead.");

    public async Task<PageResult<Lead>> ListVisibleAsync(
        Caller caller,
        PageQuery page,
        CancellationToken cancellationToken = default)
    {
        var visible = db.Leads.AsNoTracking().VisibleTo(caller);

        // Earliest deadline first is a proposal; the default sort is still open under GR-079.
        var items = await visible
            .OrderBy(l => l.Deadline)
            .ThenBy(l => l.Id)
            .Skip(page.Skip)
            .Take(page.Size)
            .ToListAsync(cancellationToken);

        return new PageResult<Lead>(items, page.Page, page.Size, await visible.CountAsync(cancellationToken));
    }
}
