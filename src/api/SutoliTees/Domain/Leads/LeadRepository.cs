using Microsoft.EntityFrameworkCore;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Customers;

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

    /// <summary>
    /// <c>GET /leads</c> (ADR 0025): page, size, stage, search (customer name), sort and id, all
    /// optional. The scope filter is the existing <see cref="ScopeQueries.VisibleTo(IQueryable{Lead}, IQueryable{Domain.Employees.Employee}, Caller)"/>;
    /// a missing or out-of-scope id is an empty page, never 404.
    /// </summary>
    public async Task<PageResult<LeadResponse>> ListAsync(
        Caller caller,
        PageQuery page,
        string? stage,
        string? search,
        Guid? id,
        CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(stage) && !Stages.All.Contains(stage, StringComparer.Ordinal))
        {
            throw ApiException.Unprocessable("stage", "out_of_range", "The stage must be new, contacted, quotation, won or lost.");
        }

        var sort = page.Sort ?? "deadline";
        if (sort is not ("deadline" or "quantity"))
        {
            throw ApiException.Unprocessable("sort", "out_of_range", "The sort must be deadline or quantity.");
        }

        var query = db.Leads.AsNoTracking().VisibleTo(db.Employees, caller);

        if (!string.IsNullOrWhiteSpace(stage))
        {
            query = query.Where(l => l.Stage == stage);
        }

        if (id is { } wanted)
        {
            query = query.Where(l => l.Id == wanted);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{CustomerRepository.EscapeLike(search.Trim())}%";
            query = query.Where(l =>
                db.Customers.Any(c => c.Id == l.CustomerId && EF.Functions.Like(c.Name, pattern, CustomerRepository.LikeEscapeCharacter)));
        }

        var total = await query.CountAsync(cancellationToken);
        var pageQuery = sort == "quantity"
            ? query.OrderByDescending(l => l.Quantity).ThenBy(l => l.Id)
            : query.OrderBy(l => l.Deadline).ThenBy(l => l.Id);

        var items = await pageQuery.Skip(page.Skip).Take(page.Size).ToListAsync(cancellationToken);
        var responses = await ToResponsesAsync(items, cancellationToken);

        return new PageResult<LeadResponse>(responses, page.Page, page.Size, total);
    }

    /// <summary>The full lead item (ADR 0025) for one visible lead; missing or out of scope is 404.</summary>
    public async Task<LeadResponse> GetResponseAsync(Guid id, Caller caller, CancellationToken cancellationToken = default)
    {
        var lead = await GetVisibleAsync(id, caller, cancellationToken);
        return (await ToResponsesAsync([lead], cancellationToken))[0];
    }

    /// <summary>
    /// The full lead item for a lead the caller just created. No scope check: creating a lead
    /// does not make the creator its owner (ADR 0013), and the 201 answers with the stored lead.
    /// </summary>
    public async Task<LeadResponse> ForLeadAsync(Lead lead, CancellationToken cancellationToken = default) =>
        (await ToResponsesAsync([lead], cancellationToken))[0];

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

    private async Task<List<LeadResponse>> ToResponsesAsync(
        IReadOnlyList<Lead> leads,
        CancellationToken cancellationToken)
    {
        if (leads.Count == 0)
        {
            return [];
        }

        var leadIds = leads.Select(l => l.Id).ToList();
        var customerIds = leads.Select(l => l.CustomerId).Distinct().ToList();

        var customerNames = await db.Customers.AsNoTracking()
            .Where(c => customerIds.Contains(c.Id))
            .Select(c => new { c.Id, c.Name })
            .ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken);

        var history = await db.Set<OwnershipChange>().AsNoTracking()
            .Where(h => leadIds.Contains(h.LeadId))
            .OrderBy(h => h.Sequence)
            .ToListAsync(cancellationToken);

        var ownerIds = leads.Where(l => l.OwnerEmployeeId != null).Select(l => l.OwnerEmployeeId!.Value)
            .Concat(history.Select(h => h.OwnerEmployeeId))
            .Distinct()
            .ToList();

        var employeeNames = await db.Employees.AsNoTracking()
            .Where(e => ownerIds.Contains(e.Id))
            .Select(e => new { e.Id, e.Name })
            .ToDictionaryAsync(e => e.Id, e => e.Name, cancellationToken);

        return leads.Select(lead =>
        {
            var owners = history
                .Where(h => h.LeadId == lead.Id)
                .Select(h => new OwnerChangeResponse(employeeNames.GetValueOrDefault(h.OwnerEmployeeId, string.Empty), h.ChangedAt))
                .ToList();

            var ownerName = lead.OwnerEmployeeId is { } ownerId
                ? employeeNames.GetValueOrDefault(ownerId, string.Empty)
                : null;

            var customerName = lead.CustomerId == Guid.Empty || !customerNames.TryGetValue(lead.CustomerId, out var stored)
                ? lead.CustomerName
                : stored;

            return new LeadResponse(
                lead.Id,
                lead.CustomerId,
                customerName,
                lead.Quantity,
                lead.Sizes,
                lead.Colours,
                lead.Deadline,
                lead.Stage,
                lead.LostReason,
                ownerName,
                lead.NextFollowUpDate,
                owners,
                lead.FirstContactedAt,
                lead.Amount);
        }).ToList();
    }

    private async Task<Lead> SingleVisibleAsync(
        IQueryable<Lead> leads,
        Guid id,
        Caller caller,
        CancellationToken cancellationToken) =>
        await leads.VisibleTo(db.Employees, caller).SingleOrDefaultAsync(l => l.Id == id, cancellationToken) ?? throw NoSuchLead();
}
