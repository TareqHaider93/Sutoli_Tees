namespace SutoliTees.Domain.Leave;

/// <summary>
/// Counts the working days a span covers. ADR 0001: Friday and Saturday are the weekend, so
/// neither is counted.
/// </summary>
public static class WorkingDays
{
    public static int Count(DateOnly start, DateOnly end)
    {
        var counted = 0;

        for (var day = start; day <= end; day = day.AddDays(1))
        {
            if (IsWorkingDay(day))
            {
                counted++;
            }
        }

        return counted;
    }

    public static bool IsWorkingDay(DateOnly day) =>
        day.DayOfWeek is not (DayOfWeek.Friday or DayOfWeek.Saturday);
}
