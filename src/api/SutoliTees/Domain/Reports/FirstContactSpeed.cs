using System.Globalization;
using SutoliTees.Common;

namespace SutoliTees.Domain.Reports;

/// <summary>
/// The ready-made first-contact speed text (ADR 0025): working time from assignment to
/// first_contacted_at, rounded to the minute half-to-even, as "45 minutes", "1 hour 20 minutes",
/// "2 hours".
/// </summary>
public static class FirstContactSpeed
{
    public static string Text(DateTimeOffset assignedAt, DateTimeOffset firstContactedAt)
    {
        var elapsed = WorkingHours.Elapsed(assignedAt, firstContactedAt);
        var minutes = (long)Math.Round(elapsed.TotalMinutes, MidpointRounding.ToEven);
        var hours = minutes / 60;
        var rest = minutes % 60;

        if (hours == 0)
        {
            return minutes == 1 ? "1 minute" : $"{minutes.ToString(CultureInfo.InvariantCulture)} minutes";
        }

        var hourText = hours == 1 ? "1 hour" : $"{hours.ToString(CultureInfo.InvariantCulture)} hours";
        if (rest == 0)
        {
            return hourText;
        }

        var minuteText = rest == 1 ? "1 minute" : $"{rest.ToString(CultureInfo.InvariantCulture)} minutes";
        return $"{hourText} {minuteText}";
    }
}
