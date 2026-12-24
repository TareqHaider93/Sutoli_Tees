using FluentAssertions;
using SutoliTees.Common;
using SutoliTees.Domain.Targets;
using Xunit;

namespace SutoliTees.Tests;

/// <summary>
/// AC22.5, AC24.7: <c>month=</c> is <c>yyyy-MM</c>, a missing value is the current Dhaka month,
/// and the month is the half-open UTC window of Dhaka midnight to Dhaka midnight (ADR 0025).
/// </summary>
public sealed class TheDhakaMonthWindowTests
{
    private static readonly CompanyTimeZone Dhaka = new(CompanyTimeZone.DefaultId);

    [Fact]
    public void a_missing_month_is_the_current_dhaka_month()
    {
        MonthParser.Parse(null, new DateOnly(2026, 12, 23)).Should().Be("2026-12");
        MonthParser.Parse("  ", new DateOnly(2027, 1, 1)).Should().Be("2027-01");
        MonthParser.Current(new DateOnly(2026, 2, 5)).Should().Be("2026-02");
    }

    [Fact]
    public void the_month_is_parsed_in_the_yyyy_mm_format()
    {
        MonthParser.Parse("2026-12", new DateOnly(2026, 12, 23)).Should().Be("2026-12");
        MonthParser.IsMonth("2026-12").Should().BeTrue();
        MonthParser.IsMonth("2026-13").Should().BeFalse();
        MonthParser.IsMonth("2026-1").Should().BeFalse();
        MonthParser.IsMonth("2026-12-01").Should().BeFalse();
        MonthParser.IsMonth(null).Should().BeFalse();

        var act = () => MonthParser.Parse("NotAMonth", new DateOnly(2026, 12, 23));

        var error = act.Should().Throw<ApiException>().Which;
        error.Status.Should().Be(422);
        error.Fields.Should().ContainSingle();
        error.Fields[0].Field.Should().Be("month");
        error.Fields[0].Code.Should().Be("out_of_range");
    }

    // Dhaka is UTC+6: the month starts at 18:00 UTC on the last day of the previous month.
    [Fact]
    public void the_month_window_runs_from_dhaka_midnight_to_dhaka_midnight_in_utc()
    {
        var window = MonthParser.Window("2026-12", Dhaka);

        window.Month.Should().Be("2026-12");
        window.StartUtc.Should().Be(new DateTimeOffset(2026, 11, 30, 18, 0, 0, TimeSpan.Zero));
        window.EndUtc.Should().Be(new DateTimeOffset(2026, 12, 31, 18, 0, 0, TimeSpan.Zero));
    }

    [Fact]
    public void a_december_window_ends_in_the_next_year()
    {
        var window = MonthParser.Window("2026-01", Dhaka);

        window.StartUtc.Should().Be(new DateTimeOffset(2025, 12, 31, 18, 0, 0, TimeSpan.Zero));
        window.EndUtc.Should().Be(new DateTimeOffset(2026, 1, 31, 18, 0, 0, TimeSpan.Zero));
    }

    // Money is plain decimal text, invariant dot, two decimals, no sign or grouping (ADR 0025).
    [Theory]
    [InlineData(0, "0.00")]
    [InlineData(500000, "500000.00")]
    [InlineData(120000.5, "120000.50")]
    public void money_is_plain_decimal_text_with_two_decimals(decimal amount, string expected)
    {
        TargetReader.Money(amount).Should().Be(expected);
    }

    [Fact]
    public void a_target_refuses_a_month_that_is_not_yyyy_mm()
    {
        var set = () => Target.Set(Guid.NewGuid(), "December", 500000m);

        set.Should().Throw<ApiException>()
            .Which.Fields[0].Field.Should().Be("month");
    }
}
