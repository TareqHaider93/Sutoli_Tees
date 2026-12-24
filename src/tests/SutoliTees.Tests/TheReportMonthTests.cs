using FluentAssertions;
using SutoliTees.Common;
using SutoliTees.Domain.Reports;
using Xunit;

namespace SutoliTees.Tests;

/// <summary>
/// GR-030 fixes the wire format and the default; GR-029 fixes the zone that decides which month an
/// instant falls in. Both are values the report and the target read, so they are proved here.
/// </summary>
public sealed class TheReportMonthTests
{
    private static readonly CompanyTimeZone Dhaka = new(CompanyTimeZone.DefaultId);

    // AC22.5 — GR-030: month=YYYY-MM.
    [Fact]
    public void a_month_written_as_year_and_month_is_accepted()
    {
        ReportMonth.Parse("2027-01", new DateOnly(2026, 12, 24)).Should().Be(new ReportMonth(2027, 1));
    }

    [Theory]
    [InlineData("2027-1")]
    [InlineData("2027-13")]
    [InlineData("2027-00")]
    [InlineData("2027-01-15")]
    [InlineData("January 2027")]
    public void a_month_written_in_another_format_is_refused_naming_the_month_field(string value)
    {
        var parse = () => ReportMonth.Parse(value, new DateOnly(2026, 12, 24));

        var refusal = parse.Should().Throw<ApiException>().Which;
        refusal.Status.Should().Be(422);
        refusal.Fields.Should().ContainSingle().Which.Field.Should().Be("month");
    }

    // AC22.5 — GR-030: an omitted month is the current Dhaka month.
    [Fact]
    public void an_omitted_month_is_the_current_company_month()
    {
        // 18:30 UTC on 31 December is 00:30 on 1 January in Dhaka, so reading the UTC month would
        // answer December and be one month wrong.
        var today = Dhaka.CompanyDate(new DateTimeOffset(2026, 12, 31, 18, 30, 0, TimeSpan.Zero));

        ReportMonth.Parse(null, today).Should().Be(new ReportMonth(2027, 1));
    }

    // AC22.5 and AC24.7 — GR-029: the month is decided in the company's zone.
    [Fact]
    public void an_instant_belongs_to_the_month_it_falls_in_dhaka_and_not_in_utc()
    {
        var instant = new DateTimeOffset(2026, 12, 31, 18, 30, 0, TimeSpan.Zero);

        new ReportMonth(2027, 1).Contains(instant, Dhaka).Should().BeTrue();
        new ReportMonth(2026, 12).Contains(instant, Dhaka).Should().BeFalse();
    }

    // AC22.5 — a month boundary is a span, not a single date.
    [Fact]
    public void an_instant_in_another_month_does_not_belong_to_this_one()
    {
        var instant = new DateTimeOffset(2027, 2, 1, 0, 0, 0, TimeSpan.Zero);

        new ReportMonth(2027, 1).Contains(instant, Dhaka).Should().BeFalse();
    }
}
