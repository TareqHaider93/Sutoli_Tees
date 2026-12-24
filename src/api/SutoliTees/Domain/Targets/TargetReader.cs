using System.Globalization;
using Microsoft.EntityFrameworkCore;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Leads;

namespace SutoliTees.Domain.Targets;

/// <summary>
/// <c>GET /targets/me</c> (ADR 0025): the caller's own monthly target (null when no row — AC24.3)
/// and the won revenue of their won leads attributed to the Dhaka month by stage_changed_at
/// (GR-029, GR-072). Plain decimal text, invariant dot, two decimals, no sign or grouping.
/// </summary>
public sealed class TargetReader(SutoliTeesDbContext db)
{
    public async Task<MonthlyTargetResponse> ReadMineAsync(
        Caller caller,
        MonthWindow window,
        CancellationToken cancellationToken = default)
    {
        var target = await db.Targets.AsNoTracking()
            .Where(t => t.EmployeeId == caller.EmployeeId && t.Month == window.Month)
            .Select(t => (decimal?)t.Amount)
            .FirstOrDefaultAsync(cancellationToken);

        // Summed in memory: SQLite cannot aggregate a decimal column on the server.
        var wonAmounts = await db.Leads.AsNoTracking()
            .Where(l => l.OwnerEmployeeId == caller.EmployeeId
                && l.Stage == Stages.Won
                && l.StageChangedAt >= window.StartUtc
                && l.StageChangedAt < window.EndUtc)
            .Select(l => l.Amount ?? 0m)
            .ToListAsync(cancellationToken);
        var wonRevenue = wonAmounts.Sum();

        return new MonthlyTargetResponse(
            window.Month,
            target is null ? null : Money(target.Value),
            Money(wonRevenue));
    }

    public static string Money(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);
}
