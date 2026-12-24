using SutoliTees.Common;
using SutoliTees.Domain.Leave;
using SutoliTees.Domain.Shifts;

namespace SutoliTees.Domain.Reports;

/// <summary>
/// GR-071: working hours from the lead's creation to the moment its stage first moved into
/// `contacted` — shift hours on working days only, judged in `Asia/Dhaka`. A lead never moved into
/// `contacted` has no figure at all: not a zero, and not a missing row.
/// </summary>
/// <remarks>
/// The 2-working-hour deadline of requirement 11 counts the same hours and belongs to bolt 004.
/// When that lands, one of the two must call the other; a second definition of "working hours" is
/// how the two rules drift apart.
/// </remarks>
public static class FirstContactSpeed
{
    public static decimal? WorkingHours(
        DateTimeOffset createdAt,
        DateTimeOffset? firstContactedAt,
        CompanyTimeZone company,
        IReadOnlyList<Shift> shifts)
    {
        if (firstContactedAt is null)
        {
            return null;
        }

        var from = company.ToCompany(createdAt);
        var to = company.ToCompany(firstContactedAt.Value);
        var minutes = 0L;

        for (var day = DateOnly.FromDateTime(from.DateTime); day <= DateOnly.FromDateTime(to.DateTime); day = day.AddDays(1))
        {
            // ADR 0001: Friday and Saturday are the weekend, so no shift hour on them counts.
            if (!WorkingDays.IsWorkingDay(day))
            {
                continue;
            }

            foreach (var shift in shifts)
            {
                var windowStart = At(day, shift.StartTime, company);
                var windowEnd = At(day, shift.EndTime, company);

                var start = from > windowStart ? from : windowStart;
                var end = to < windowEnd ? to : windowEnd;

                if (end > start)
                {
                    // Whole minutes, so the hours are summed without a floating-point term.
                    minutes += (end - start).Ticks / TimeSpan.TicksPerMinute;
                }
            }
        }

        return minutes / 60m;
    }

    // The shift times are wall-clock definitions of the company's day (GR-027), so the window is
    // built in the company's zone rather than read as an instant.
    private static DateTimeOffset At(DateOnly day, TimeOnly time, CompanyTimeZone company)
    {
        var local = day.ToDateTime(time);
        return new DateTimeOffset(local, company.Zone.GetUtcOffset(local));
    }
}
