using SutoliTees.Common;

namespace SutoliTees.Domain.Assignment;

/// <summary>
/// The two-working-hour deadline: computed from the assignment instant, never stored
/// (ADR 0006; ADR 0017 GR-036). The rule lives in <see cref="WorkingHours"/>; this seam names it
/// for the assignment engine.
/// </summary>
public static class WorkClock
{
    public static readonly TimeSpan Deadline = TimeSpan.FromHours(2);

    public static DateTimeOffset DueAt(DateTimeOffset assignedAt) => WorkingHours.Add(assignedAt, Deadline);
}
