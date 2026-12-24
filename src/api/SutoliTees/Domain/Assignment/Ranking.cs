using Microsoft.EntityFrameworkCore;
using SutoliTees.Data;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;

namespace SutoliTees.Domain.Assignment;

/// <summary>
/// Orders the eligible candidates once: fewest open leads all-time (new, contacted, quotation);
/// then the earliest <c>created_at</c> of the lead the salesperson most recently received; a
/// salesperson who never held a lead ranks first; employee id last so the order is deterministic
/// (ADR 0017 GR-035, GR-039, GR-041).
/// </summary>
public sealed class Ranking(SutoliTeesDbContext db)
{
    public async Task<Employee?> BestAsync(
        IReadOnlyList<Employee> candidates,
        CancellationToken cancellationToken = default)
    {
        if (candidates.Count == 0)
        {
            return null;
        }

        var ids = candidates.Select(c => c.Id).ToList();
        var openCounts = await db.Leads.AsNoTracking()
            .Where(l => l.OwnerEmployeeId != null && ids.Contains(l.OwnerEmployeeId.Value) && Stages.Open.Contains(l.Stage))
            .GroupBy(l => l.OwnerEmployeeId!.Value)
            .Select(g => new { EmployeeId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.EmployeeId, x => x.Count, cancellationToken);

        var scored = new List<(Employee Employee, int Open, DateTimeOffset? LastCreated)>();
        foreach (var candidate in candidates)
        {
            openCounts.TryGetValue(candidate.Id, out var open);

            // The lead most recently received by this salesperson, whether or not still held.
            var lastReceived = await db.Set<OwnershipChange>().AsNoTracking()
                .Where(h => h.OwnerEmployeeId == candidate.Id)
                .OrderByDescending(h => h.Sequence)
                .Select(h => new { h.LeadId })
                .FirstOrDefaultAsync(cancellationToken);

            DateTimeOffset? lastCreated = null;
            if (lastReceived is not null)
            {
                lastCreated = await db.Leads.AsNoTracking()
                    .Where(l => l.Id == lastReceived.LeadId)
                    .Select(l => (DateTimeOffset?)l.CreatedAt)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            scored.Add((candidate, open, lastCreated));
        }

        return scored
            .OrderBy(s => s.Open)
            .ThenBy(s => s.LastCreated.HasValue)
            .ThenBy(s => s.LastCreated ?? DateTimeOffset.MaxValue)
            .ThenBy(s => s.Employee.Id)
            .First()
            .Employee;
    }
}
