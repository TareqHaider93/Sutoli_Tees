using FluentAssertions;
using SutoliTees.Common;
using SutoliTees.Domain.Reports;
using SutoliTees.Domain.Shifts;
using Xunit;

namespace SutoliTees.Tests;

public sealed class ALeadsFirstContactSpeedTests
{
    private static readonly CompanyTimeZone Dhaka = new(CompanyTimeZone.DefaultId);

    private static readonly IReadOnlyList<Shift> BothShifts =
    [
        Shift.Create("10:00-16:00", new TimeOnly(10, 0), new TimeOnly(16, 0)),
        Shift.Create("16:00-22:00", new TimeOnly(16, 0), new TimeOnly(22, 0)),
    ];

    private static DateTimeOffset DhakaTime(int day, int hour, int minute = 0) =>
        new(2027, 1, day, hour, minute, 0, TimeSpan.FromHours(6));

    // AC23.1 — a lead that reached contacted shows a first-contact speed.
    [Fact]
    public void a_lead_that_reached_contacted_shows_its_first_contact_speed()
    {
        // Sunday 10:00 to Sunday 13:00 — three hours inside one shift, on a working day.
        var hours = FirstContactSpeed.WorkingHours(DhakaTime(10, 10), DhakaTime(10, 13), Dhaka, BothShifts);

        hours.Should().Be(3m);
    }

    // AC23.2 — a lead never moved to contacted has no figure at all: not a zero, and not dropped.
    [Fact]
    public void a_lead_never_moved_to_contacted_has_no_speed()
    {
        var hours = FirstContactSpeed.WorkingHours(DhakaTime(10, 10), null, Dhaka, BothShifts);

        hours.Should().BeNull();
    }

    // AC23.3 — the sooner-contacted lead shows the smaller figure, so the number orders the leads.
    [Fact]
    public void the_sooner_contacted_lead_shows_the_smaller_speed()
    {
        var sooner = FirstContactSpeed.WorkingHours(DhakaTime(10, 10), DhakaTime(10, 11), Dhaka, BothShifts);
        var later = FirstContactSpeed.WorkingHours(DhakaTime(10, 10), DhakaTime(10, 15), Dhaka, BothShifts);

        sooner.Should().BeLessThan(later!.Value);
    }

    // AC23.4 — GR-071 rules the unit: shift hours on working days only.
    [Fact]
    public void only_shift_hours_are_counted_and_no_hour_outside_a_shift()
    {
        // Sunday 08:00 to Sunday 20:00: only 10:00-16:00 and 16:00-22:00 count, so 12 hours, not 12
        // of the 12 elapsed and not the 2 before the first shift.
        var hours = FirstContactSpeed.WorkingHours(DhakaTime(10, 8), DhakaTime(10, 20), Dhaka, BothShifts);

        hours.Should().Be(10m);
    }

    // AC23.4 — Friday and Saturday are the weekend, so no shift hour on them counts.
    [Fact]
    public void a_friday_and_a_saturday_contribute_no_hours()
    {
        // Thursday 21:00 to Sunday 10:00. Thursday adds 1 hour, Friday and Saturday add none,
        // Sunday's 10:00 is the moment of contact and adds nothing.
        var hours = FirstContactSpeed.WorkingHours(DhakaTime(7, 21), DhakaTime(10, 10), Dhaka, BothShifts);

        hours.Should().Be(1m);
    }

    // AC23.4 — the moment is judged in the company's zone, not in UTC.
    [Fact]
    public void the_boundary_is_judged_in_dhaka_time_and_not_in_utc()
    {
        // 18:30 UTC on Saturday is 00:30 Sunday in Dhaka, so the whole span is a working Sunday:
        // 10:00-16:00 and 16:00-22:00, 12 hours. Read in UTC it would start on a Saturday and
        // contribute nothing.
        var createdAt = new DateTimeOffset(2027, 1, 9, 18, 30, 0, TimeSpan.Zero);
        var contactedAt = new DateTimeOffset(2027, 1, 10, 16, 30, 0, TimeSpan.Zero);

        var hours = FirstContactSpeed.WorkingHours(createdAt, contactedAt, Dhaka, BothShifts);

        hours.Should().Be(12m);
    }

}
