using Microsoft.EntityFrameworkCore;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Leads;

namespace SutoliTees.Domain.Reports;

/// <summary>
/// <c>GET /reports/leads?month=</c> (ADR 0025): every salesperson in the caller's scope with
/// won / open / lost counts for the Dhaka month a lead's stage last changed in (GR-029), and the
/// month's whole first-contact list. Reads only, no lock (bolt 005 design).
/// </summary>
public sealed class LeadReportReader(SutoliTeesDbContext db)
{
    public async Task<LeadReportResponse> ReadAsync(
        Caller caller,
        MonthWindow window,
        CancellationToken cancellationToken = default)
    {
        var salespeople = await db.Employees.AsNoTracking()
            .VisibleTo(caller)
            .Where(e => e.Role == Roles.Salesperson)
            .OrderBy(e => e.Name)
            .ThenBy(e => e.Id)
            .Select(e => new { e.Id, e.Name })
            .ToListAsync(cancellationToken);

        var salespeopleIds = salespeople.Select(s => s.Id).ToList();
        var rawLeads = await db.Leads.AsNoTracking()
            .Where(l => l.OwnerEmployeeId != null
                && salespeopleIds.Contains(l.OwnerEmployeeId.Value)
                && l.StageChangedAt >= window.StartUtc
                && l.StageChangedAt < window.EndUtc)
            .Select(l => new
            {
                LeadId = l.Id,
                OwnerEmployeeId = l.OwnerEmployeeId!.Value,
                l.Stage,
                l.CustomerId,
                l.FirstContactedAt,
                l.CreatedAt,
            })
            .ToListAsync(cancellationToken);
        var inMonth = rawLeads
            .Select(l => new MonthLead(l.LeadId, l.OwnerEmployeeId, l.Stage, l.CustomerId, l.FirstContactedAt, l.CreatedAt))
            .ToList();

        var counts = salespeopleIds.ToDictionary(id => id, _ => (Won: 0, Open: 0, Lost: 0));
        foreach (var lead in inMonth)
        {
            var current = counts[lead.OwnerEmployeeId];
            counts[lead.OwnerEmployeeId] = lead.Stage switch
            {
                Stages.Won => current with { Won = current.Won + 1 },
                Stages.Lost => current with { Lost = current.Lost + 1 },
                _ when Stages.Open.Contains(lead.Stage, StringComparer.Ordinal) => current with { Open = current.Open + 1 },
                _ => current,
            };
        }

        var rows = salespeople
            .Select(s =>
            {
                var count = counts[s.Id];
                return new SalespersonReportRow(s.Id, s.Name, count.Won, count.Open, count.Lost);
            })
            .ToList();

        var firstContacts = await FirstContactsAsync(inMonth, cancellationToken);

        return new LeadReportResponse(window.Month, rows, firstContacts);
    }

    private async Task<List<FirstContactRow>> FirstContactsAsync(
        IReadOnlyList<MonthLead> inMonth,
        CancellationToken cancellationToken)
    {
        if (inMonth.Count == 0)
        {
            return [];
        }

        var leadIds = inMonth.Select(l => l.LeadId).ToList();
        var customerIds = inMonth.Select(l => l.CustomerId).Distinct().ToList();

        var customerNames = await db.Customers.AsNoTracking()
            .Where(c => customerIds.Contains(c.Id))
            .Select(c => new { c.Id, c.Name })
            .ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken);

        // The assignment instant is the changed_at of the history row that gave the lead to its
        // current owner (GR-071) — the last row naming that owner.
        var history = await db.Set<OwnershipChange>().AsNoTracking()
            .Where(h => leadIds.Contains(h.LeadId))
            .OrderBy(h => h.Sequence)
            .ToListAsync(cancellationToken);

        return inMonth
            .OrderBy(l => customerNames.GetValueOrDefault(l.CustomerId, string.Empty))
            .ThenBy(l => l.LeadId)
            .Select(lead =>
            {
                string? speed = null;
                if (lead.FirstContactedAt is { } contacted)
                {
                    var lastOwnerRow = history.LastOrDefault(h => h.LeadId == lead.LeadId && h.OwnerEmployeeId == lead.OwnerEmployeeId);
                    var assignedAt = lastOwnerRow?.ChangedAt ?? lead.CreatedAt;
                    speed = FirstContactSpeed.Text(assignedAt, contacted);
                }

                return new FirstContactRow(
                    lead.LeadId,
                    customerNames.GetValueOrDefault(lead.CustomerId, string.Empty),
                    speed);
            })
            .ToList();
    }

    private sealed record MonthLead(
        Guid LeadId,
        Guid OwnerEmployeeId,
        string Stage,
        Guid CustomerId,
        DateTimeOffset? FirstContactedAt,
        DateTimeOffset CreatedAt);
}
