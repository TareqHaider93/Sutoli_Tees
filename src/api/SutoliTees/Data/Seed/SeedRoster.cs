using Microsoft.EntityFrameworkCore;
using SutoliTees.Domain.Shifts;

namespace SutoliTees.Data.Seed;

/// <summary>
/// Bolt 003's seed (ADR 0022). The two shifts are exactly the rows the brief names (AC13.1), so they
/// are stored here and nowhere else. The roster week and the leave fixture need the employee rows
/// the demo seed creates (ADR 0022 GR-024/GR-025); the ids are fixed here so the employee seed can
/// reference the same shifts.
/// </summary>
public sealed partial class Seeder
{
    /// <summary>10:00-16:00 Dhaka = 04:00-10:00 UTC (ADR 0016 GR-027).</summary>
    public static readonly Guid FirstShiftId = new("11111111-1111-4111-8111-111111111111");

    /// <summary>16:00-22:00 Dhaka = 10:00-16:00 UTC (ADR 0016 GR-027).</summary>
    public static readonly Guid SecondShiftId = new("22222222-2222-4222-8222-222222222222");

    private async Task SeedRosterAsync(CancellationToken cancellationToken)
    {
        // Only the two shifts: no third row, and a repeated run adds nothing (AC13.1).
        if (!await db.Shifts.AnyAsync(cancellationToken))
        {
            db.Shifts.Add(Shift.Define(
                FirstShiftId,
                "10:00-16:00",
                new DateTimeOffset(2026, 1, 1, 4, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.Zero)));
            db.Shifts.Add(Shift.Define(
                SecondShiftId,
                "16:00-22:00",
                new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 1, 1, 16, 0, 0, TimeSpan.Zero)));
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
