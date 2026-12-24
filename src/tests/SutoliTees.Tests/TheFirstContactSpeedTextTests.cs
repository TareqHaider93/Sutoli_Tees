using FluentAssertions;
using SutoliTees.Domain.Reports;
using Xunit;

namespace SutoliTees.Tests;

/// <summary>
/// AC23.1, AC23.3, AC23.4: the first-contact speed text is the working time from assignment to
/// first contact, rounded to the minute half-to-even (ADR 0025).
/// </summary>
public sealed class TheFirstContactSpeedTextTests
{
    // 2026-12-24 is a Thursday, inside the 04:00–16:00 UTC shift.
    private static readonly DateTimeOffset Assigned = new(2026, 12, 24, 6, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(0.5, "0 minutes")]
    [InlineData(1, "1 minute")]
    [InlineData(45, "45 minutes")]
    [InlineData(60, "1 hour")]
    [InlineData(61, "1 hour 1 minute")]
    [InlineData(80, "1 hour 20 minutes")]
    [InlineData(120, "2 hours")]
    public void the_text_reads_hours_and_minutes_rounded_to_the_minute(double minutes, string expected)
    {
        var contacted = Assigned.AddMinutes(minutes);

        FirstContactSpeed.Text(Assigned, contacted).Should().Be(expected);
    }

    // Half-to-even: 2.5 minutes rounds to 2, 3.5 minutes rounds to 4.
    [Fact]
    public void the_rounding_is_half_to_even()
    {
        FirstContactSpeed.Text(Assigned, Assigned.AddSeconds(150)).Should().Be("2 minutes");
        FirstContactSpeed.Text(Assigned, Assigned.AddSeconds(210)).Should().Be("4 minutes");
    }

    // AC23.3 — the sooner-contacted lead shows the smaller figure.
    [Fact]
    public void the_sooner_contacted_lead_shows_the_smaller_speed()
    {
        var sooner = FirstContactSpeed.Text(Assigned, Assigned.AddMinutes(20));
        var later = FirstContactSpeed.Text(Assigned, Assigned.AddMinutes(90));

        sooner.Should().Be("20 minutes");
        later.Should().Be("1 hour 30 minutes");
    }

    // Weekend hours do not count: Thursday 15:30 UTC to Sunday 05:30 UTC is two working hours.
    [Fact]
    public void only_working_hours_count_between_assignment_and_contact()
    {
        var thursdayEvening = new DateTimeOffset(2026, 12, 24, 15, 30, 0, TimeSpan.Zero);
        var sundayMorning = new DateTimeOffset(2026, 12, 27, 5, 30, 0, TimeSpan.Zero);

        FirstContactSpeed.Text(thursdayEvening, sundayMorning).Should().Be("2 hours");
    }
}
