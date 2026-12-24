using System.Globalization;

namespace SutoliTees.Common;

/// <summary>
/// One Dhaka calendar month as a half-open UTC window: <c>[00:00 Dhaka on the 1st, 00:00 Dhaka on
/// the 1st of the next month)</c> (ADR 0016 GR-030; ADR 0019 GR-029; ADR 0025). The report, the
/// target's won revenue and the seed all read this one window.
/// </summary>
public sealed record MonthWindow(string Month, DateTimeOffset StartUtc, DateTimeOffset EndUtc);

/// <summary>
/// Parses <c>month=</c> as <c>yyyy-MM</c> (ADR 0016 GR-030; ADR 0025). A missing value means the
/// current Dhaka month, computed once per request from the same instant as everything else.
/// </summary>
public static class MonthParser
{
    public static bool IsMonth(string? raw)
    {
        if (string.IsNullOrEmpty(raw) || raw.Length != 7 || raw[4] != '-')
        {
            return false;
        }

        return DateOnly.TryParseExact(
            raw + "-01",
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out _);
    }

    public static string Parse(string? raw, DateOnly todayDhaka)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return Current(todayDhaka);
        }

        if (!IsMonth(raw))
        {
            throw ApiException.Unprocessable("month", "out_of_range", "The month must be yyyy-MM.");
        }

        return raw;
    }

    public static string Current(DateOnly todayDhaka) =>
        $"{todayDhaka.Year.ToString("D4", CultureInfo.InvariantCulture)}-{todayDhaka.Month.ToString("D2", CultureInfo.InvariantCulture)}";

    public static MonthWindow Window(string month, CompanyTimeZone zone)
    {
        var first = new DateTime(
            int.Parse(month[..4], CultureInfo.InvariantCulture),
            int.Parse(month[5..], CultureInfo.InvariantCulture),
            1, 0, 0, 0, DateTimeKind.Unspecified);
        var next = first.AddMonths(1);

        return new MonthWindow(
            month,
            new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(first, zone.Zone), TimeSpan.Zero),
            new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(next, zone.Zone), TimeSpan.Zero));
    }
}
