using System.Globalization;
using SutoliTees.Common;

namespace SutoliTees.Domain.Reports;

/// <summary>
/// The month a report and a target view read. GR-030 fixes the wire format `YYYY-MM` and the
/// default; GR-029 fixes the zone that decides which month an instant falls in.
/// </summary>
public sealed record ReportMonth(int Year, int Month)
{
    public static ReportMonth Of(DateOnly companyDate) => new(companyDate.Year, companyDate.Month);

    /// <param name="todayInCompanyZone">
    /// The civil date in the company's zone, so an omitted month is the current Dhaka month and
    /// never the UTC one.
    /// </param>
    public static ReportMonth Parse(string? value, DateOnly todayInCompanyZone)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Of(todayInCompanyZone);
        }

        // Appending the day is what makes the parse strict: "2026-1" and "2026-12-01" both fail
        // rather than being widened into a month nobody asked for.
        if (!DateOnly.TryParseExact(
                $"{value}-01",
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var first))
        {
            throw ApiException.Unprocessable("month", "bad_format", "The month is written as YYYY-MM.");
        }

        return Of(first);
    }

    /// <summary>GR-029: the month is decided in the company's zone, not in UTC.</summary>
    public bool Contains(DateTimeOffset instant, CompanyTimeZone company) =>
        Of(company.CompanyDate(instant)) == this;
}
