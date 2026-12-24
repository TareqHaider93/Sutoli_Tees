using Microsoft.EntityFrameworkCore;
using SutoliTees.Common;
using SutoliTees.Domain.Targets;

namespace SutoliTees.Data.Seed;

/// <summary>
/// The demo's monthly targets (ADR 0025): one target of 500000.00 taka for each of the five
/// salespeople, in the current Dhaka month. Each (salesperson, month) pair is seeded once.
/// </summary>
public sealed partial class Seeder
{
    private const decimal SeedTargetAmount = 500000.00m;

    private async Task SeedTargetsAsync(CancellationToken cancellationToken)
    {
        var month = MonthParser.Current(zone.CompanyDate(clock.UtcNow));

        var salespersonIds = await db.Employees.AsNoTracking()
            .Where(e => e.Login == KarimEmail
                || e.Login == SalmaEmail
                || e.Login == RahimEmail
                || e.Login == NabilaEmail
                || e.Login == FarhanEmail)
            .Select(e => e.Id)
            .ToListAsync(cancellationToken);

        foreach (var employeeId in salespersonIds)
        {
            var exists = await db.Targets.AsNoTracking()
                .AnyAsync(t => t.EmployeeId == employeeId && t.Month == month, cancellationToken);
            if (exists)
            {
                continue;
            }

            db.Targets.Add(Target.Set(employeeId, month, SeedTargetAmount));
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
