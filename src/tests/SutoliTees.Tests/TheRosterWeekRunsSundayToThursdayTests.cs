using FluentAssertions;
using SutoliTees.Domain.Roster;
using Xunit;

namespace SutoliTees.Tests;

public sealed class TheRosterWeekRunsSundayToThursdayTests
{
    // AC13.2 — the week boundary GR-028 rules, which "the roster for a week" depends on.
    [Theory]
    [InlineData("2027-01-10")] // Sunday, the first day of its own week
    [InlineData("2027-01-11")]
    [InlineData("2027-01-14")] // Thursday, the last day of that week
    public void every_working_day_resolves_to_the_sunday_that_starts_its_week(string date)
    {
        RosterWeek.Starting(DateOnly.Parse(date)).Should().Be(new DateOnly(2027, 1, 10));
    }

    // AC13.2 — Friday and Saturday lie outside every roster week, so a date in them belongs to
    // the week that ended on the Thursday before.
    [Theory]
    [InlineData("2027-01-08")] // Friday
    [InlineData("2027-01-09")] // Saturday
    public void a_weekend_date_resolves_to_the_week_that_ended_before_it(string date)
    {
        RosterWeek.Starting(DateOnly.Parse(date)).Should().Be(new DateOnly(2027, 1, 3));
    }

    [Theory]
    [InlineData("2027-01-10", true)]
    [InlineData("2027-01-14", true)]
    [InlineData("2027-01-08", false)]
    [InlineData("2027-01-09", false)]
    public void only_sunday_to_thursday_belong_to_a_roster_week(string date, bool expected)
    {
        RosterWeek.Contains(DateOnly.Parse(date)).Should().Be(expected);
    }

    // AC13.2 — a weekday plus a week resolves to one calendar date (GR-064).
    [Fact]
    public void a_weekday_resolves_to_its_date_inside_its_week()
    {
        RosterWeek.DateOf(DayOfWeek.Wednesday, new DateOnly(2027, 1, 10)).Should().Be(new DateOnly(2027, 1, 13));
    }

    [Fact]
    public void a_weekend_weekday_has_no_date_inside_a_roster_week()
    {
        var resolve = () => RosterWeek.DateOf(DayOfWeek.Friday, new DateOnly(2027, 1, 10));

        resolve.Should().Throw<ArgumentOutOfRangeException>();
    }
}
