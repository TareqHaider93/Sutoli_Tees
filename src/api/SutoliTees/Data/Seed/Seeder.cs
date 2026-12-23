using Microsoft.EntityFrameworkCore;

namespace SutoliTees.Data.Seed;

/// <summary>
/// Loads invented data at container start, so a fresh clone is tryable at once
/// (instructions.md §Build item 4).
/// </summary>
/// <remarks>
/// <para>
/// <b>This seeder loads nothing today, and that is not an oversight.</b> The figures it would
/// need are open questions:
/// </para>
/// <list type="bullet">
///   <item><description><b>GR-078</b> — the seed data volumes. <c>srs.md</c> raises it and no
///   story, epic or checkpoint names it.</description></item>
///   <item><description><b>GR-011</b> — the login identifier, so a seeded user can be signed
///   in with.</description></item>
///   <item><description><b>GR-073</b> — each salesperson's monthly target figure.</description></item>
///   <item><description><b>GR-079</b> — what a lead's money amount is.</description></item>
/// </list>
/// <para>
/// The brief supplies only the counts a demo needs to show: 5 sales staff, 2 of them senior, 6
/// print operators, two shifts 10:00–16:00 and 16:00–22:00, and a 300-piece lead. Those are the
/// demo scenario's shape, not a seed specification.
/// </para>
/// </remarks>
public sealed partial class Seeder(SutoliTeesDbContext db, ILogger<Seeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await db.Database.EnsureCreatedAsync(cancellationToken);
        await SeedRosterAsync(cancellationToken);

        logger.LogInformation(
            "No seed data is defined. GR-078 (volumes), GR-011 (login identifier), GR-073 (target figures) and GR-079 (money amount) are open.");
    }
}
