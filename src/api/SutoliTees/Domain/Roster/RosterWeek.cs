using SutoliTees.Common;

namespace SutoliTees.Domain.Roster;

/// <summary>
/// The roster week: an ISO week, Monday 00:00 to Sunday 23:59 Dhaka time (ADR 0016 GR-028). The
/// <c>week=</c> parameter names its Monday; a missing parameter means the current week in Dhaka,
/// computed once at the start of the request so a request crossing midnight cannot see two days
/// (ADR 0016 GR-030).
/// </summary>
public static class RosterWeek
{
    public static DateOnly MondayOf(DateOnly day)
    {
        // DayOfWeek: Sunday = 0 … Saturday = 6. Monday is 1, so Sunday belongs to the week that
        // began six days earlier.
        var offset = ((int)day.DayOfWeek + 6) % 7;
        return day.AddDays(-offset);
    }

    public static DateOnly ParseMonday(string? raw, DateOnly todayDhaka)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return MondayOf(todayDhaka);
        }

        if (!DateOnly.TryParseExact(raw, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var day))
        {
            throw ApiException.Unprocessable("week", "out_of_range", "The week must be yyyy-MM-dd and name a Monday.");
        }

        if (day.DayOfWeek != DayOfWeek.Monday)
        {
            throw ApiException.Unprocessable("week", "not_a_monday", "The week must name the Monday of the week.");
        }

        return day;
    }
}
