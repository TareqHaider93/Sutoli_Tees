using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SutoliTees.Common;

namespace SutoliTees.Data.Seed;

/// <summary>
/// Loads invented data at container start, so a fresh clone is tryable at once
/// (instructions.md §Build item 4). ADR 0025 rules the demo seed's values: the accounts, the
/// password, the roster and leave, the leads and the targets; every step checks before
/// inserting, so a repeated run adds nothing.
/// </summary>
public sealed partial class Seeder(
    SutoliTeesDbContext db,
    UserManager<ApplicationUser> users,
    IClock clock,
    CompanyTimeZone zone,
    ILogger<Seeder> logger)
{
    /// <summary>The shared demo password; meets the committed policy (ADR 0025; ADR 0014).</summary>
    public const string DemoPassword = "Sutoli-Tees1!";

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await db.Database.EnsureCreatedAsync(cancellationToken);

        await SeedShiftsAsync(cancellationToken);
        await SeedEmployeesAsync(cancellationToken);
        await SeedTodayAsync(cancellationToken);
        await SeedLeadsAsync(cancellationToken);
        await SeedTargetsAsync(cancellationToken);

        logger.LogInformation(
            "The demo seed is applied: shifts, employees, today's roster/leave/attendance, leads and targets.");
    }
}
