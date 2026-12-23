namespace SutoliTees.Domain.Roster;

/// <summary>
/// The roster week: Sunday 00:00 to Thursday 23:59 Dhaka (GR-028). Friday and Saturday are the
/// weekend and fall outside every roster week, so a week has exactly five days.
/// </summary>
public static class RosterWeek
{
    public static readonly IReadOnlyList<DayOfWeek> Days =
        [DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday];

    /// <summary>The Sunday that starts the week containing <paramref name="date"/>.</summary>
    public static DateOnly Starting(DateOnly date) => date.AddDays(-(int)DaysUntilSunday(date));

    public static bool Contains(DateOnly date) => Days.Contains(date.DayOfWeek);

    /// <summary>
    /// The weekday's date inside the week that starts on <paramref name="weekStart"/>, so a
    /// roster entry stored as a weekday plus a week resolves to one calendar date.
    /// </summary>
    public static DateOnly DateOf(DayOfWeek weekday, DateOnly weekStart)
    {
        if (!Days.Contains(weekday))
        {
            // Friday and Saturday are outside every roster week (GR-028), so no date inside one
            // exists for them.
            throw new ArgumentOutOfRangeException(nameof(weekday), weekday, "A roster week runs Sunday to Thursday.");
        }

        return weekStart.AddDays(Days.ToList().IndexOf(weekday));
    }

    private static int DaysUntilSunday(DateOnly date) => (int)date.DayOfWeek;
}
