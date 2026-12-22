using FluentAssertions;
using SutoliTees.Common;
using Xunit;

namespace SutoliTees.Tests;

/// <summary>
/// ADR-0002: judge dates and deadlines in Dhaka time (UTC+6). instructions.md §Build item 10:
/// store times in UTC, show them in the company's zone.
/// </summary>
public sealed class CompanyTimeZoneTests
{
    private static readonly CompanyTimeZone Dhaka = new(CompanyTimeZone.DefaultId);

    [Fact]
    public void default_id_is_asia_dhaka()
    {
        // The zone is fixed by instructions.md §Every HR and CRM project item 2. A change here
        // is a change to a ruled value, not a preference.
        CompanyTimeZone.DefaultId.Should().Be("Asia/Dhaka");
        Dhaka.Id.Should().Be("Asia/Dhaka");
    }

    [Fact]
    public void an_unset_zone_falls_back_to_the_ruled_default()
    {
        new CompanyTimeZone(null).Id.Should().Be(CompanyTimeZone.DefaultId);
        new CompanyTimeZone("   ").Id.Should().Be(CompanyTimeZone.DefaultId);
    }

    [Fact]
    public void a_utc_instant_before_midnight_dhaka_keeps_the_previous_civil_date()
    {
        // 18:30 UTC is 00:30 the next day in Dhaka. Comparing the stored UTC date instead of the
        // company civil date is the off-by-one this type exists to prevent.
        var utc = new DateTimeOffset(2026, 1, 7, 18, 30, 0, TimeSpan.Zero);

        Dhaka.CompanyDate(utc).Should().Be(new DateOnly(2026, 1, 8));
    }

    [Fact]
    public void a_utc_instant_after_dhaka_midnight_keeps_the_same_civil_date()
    {
        var utc = new DateTimeOffset(2026, 1, 7, 6, 0, 0, TimeSpan.Zero);

        Dhaka.CompanyDate(utc).Should().Be(new DateOnly(2026, 1, 7));
    }

    [Fact]
    public void to_company_shifts_by_six_hours()
    {
        var utc = new DateTimeOffset(2026, 1, 7, 12, 0, 0, TimeSpan.Zero);

        Dhaka.ToCompany(utc).Hour.Should().Be(18);
    }

    [Fact]
    public void an_unknown_zone_id_fails_loudly_rather_than_silently_using_utc()
    {
        // Falling back to UTC would make every deadline test pass for the wrong reason.
        var act = () => new CompanyTimeZone("Not/AZone");

        act.Should().Throw<TimeZoneNotFoundException>();
    }
}
