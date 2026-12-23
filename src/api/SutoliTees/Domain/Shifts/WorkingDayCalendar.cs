namespace SutoliTees.Domain.Shifts;

/// <summary>
/// Counts working days (AC11.1, AC11.2). ADR 0001: Friday and Saturday are the weekend and are not
/// counted; Sunday is a working day. The dates are Dhaka calendar dates (ADR 0002).
/// </summary>
/// <remarks>
/// The design notes this calendar is shared with bolt 004's 2-working-hour clock and belongs in
/// <c>Common/</c>, which one developer owns; it lives here until that move is requested.
/// </remarks>
public static class WorkingDayCalendar
{
    public static bool IsWorkingDay(DateOnly day) =>
        day.DayOfWeek is not DayOfWeek.Friday and not DayOfWeek.Saturday;

    /// <summary>Inclusive of start and end; each working day covered is counted once.</summary>
    public static int CountWorkingDays(DateOnly start, DateOnly end)
    {
        var count = 0;
        for (var day = start; day <= end; day = day.AddDays(1))
        {
            if (IsWorkingDay(day))
            {
                count++;
            }
        }

        return count;
    }
}
