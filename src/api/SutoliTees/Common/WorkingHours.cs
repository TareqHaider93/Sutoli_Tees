using SutoliTees.Domain.Shifts;

namespace SutoliTees.Common;

/// <summary>
/// Working time as the two shifts define it: 10:00–22:00 Dhaka on a working day (Sunday–Thursday)
/// is 04:00–16:00 UTC on that same UTC date, continuous (ADR 0016 GR-027; ADR 0001; ADR 0006;
/// ADR 0017 GR-036). One rule, read by the 2-working-hour deadline and the first-contact speed.
/// </summary>
public static class WorkingHours
{
    private static readonly TimeSpan DayStart = TimeSpan.FromHours(4);
    private static readonly TimeSpan DayEnd = TimeSpan.FromHours(16);

    /// <summary>The instant <paramref name="duration"/> of working time after <paramref name="from"/>.</summary>
    public static DateTimeOffset Add(DateTimeOffset from, TimeSpan duration)
    {
        var at = from.ToUniversalTime();
        var remaining = duration;
        if (remaining <= TimeSpan.Zero)
        {
            return at;
        }

        var date = DateOnly.FromDateTime(at.UtcDateTime);
        while (true)
        {
            if (WorkingDayCalendar.IsWorkingDay(date))
            {
                var start = At(date, DayStart);
                var end = At(date, DayEnd);
                var cursor = at > start ? at : start;
                if (cursor < end)
                {
                    var available = end - cursor;
                    if (available >= remaining)
                    {
                        return cursor + remaining;
                    }

                    remaining -= available;
                }
            }

            date = date.AddDays(1);
            at = At(date, DayStart);
        }
    }

    /// <summary>
    /// The latest instant from which <paramref name="duration"/> of working time lands at
    /// <paramref name="to"/> or before. Used by the seed to place a lead's arrival just past its
    /// 2-working-hour deadline. Inside working time, the walk-back starts from exactly
    /// <paramref name="to"/> (so a lead placed at its deadline is due only after that minute);
    /// outside it, from the previous working day's end.
    /// </summary>
    public static DateTimeOffset Subtract(DateTimeOffset to, TimeSpan duration)
    {
        var at = to.ToUniversalTime();
        var remaining = duration;
        var date = DateOnly.FromDateTime(at.UtcDateTime);
        while (remaining > TimeSpan.Zero)
        {
            if (WorkingDayCalendar.IsWorkingDay(date))
            {
                var start = At(date, DayStart);
                var end = At(date, DayEnd);
                var cursor = at < end ? at : end;
                if (cursor > start)
                {
                    var available = cursor - start;
                    if (available >= remaining)
                    {
                        return cursor - remaining;
                    }

                    remaining -= available;
                }
            }

            date = date.AddDays(-1);
            at = At(date, DayEnd);
        }

        return at;
    }

    /// <summary>The working time inside <c>[from, to)</c>.</summary>
    public static TimeSpan Elapsed(DateTimeOffset from, DateTimeOffset to)
    {
        var start = from.ToUniversalTime();
        var end = to.ToUniversalTime();
        if (end <= start)
        {
            return TimeSpan.Zero;
        }

        var total = TimeSpan.Zero;
        for (var date = DateOnly.FromDateTime(start.UtcDateTime); date <= DateOnly.FromDateTime(end.UtcDateTime); date = date.AddDays(1))
        {
            if (!WorkingDayCalendar.IsWorkingDay(date))
            {
                continue;
            }

            var overlapStart = start > At(date, DayStart) ? start : At(date, DayStart);
            var overlapEnd = end < At(date, DayEnd) ? end : At(date, DayEnd);
            if (overlapEnd > overlapStart)
            {
                total += overlapEnd - overlapStart;
            }
        }

        return total;
    }

    private static DateTimeOffset At(DateOnly date, TimeSpan utcTimeOfDay) =>
        new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero) + utcTimeOfDay;
}
