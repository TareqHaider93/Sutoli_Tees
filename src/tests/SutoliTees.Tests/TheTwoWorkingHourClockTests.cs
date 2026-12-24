using FluentAssertions;
using SutoliTees.Common;
using SutoliTees.Domain.Assignment;
using Xunit;

namespace SutoliTees.Tests;

/// <summary>
/// AC20.1–AC20.5: the 2-working-hour clock counts only shift hours (10:00–22:00 Dhaka, which is
/// 04:00–16:00 UTC) on working days (Sunday–Thursday); Friday and Saturday give it no hours
/// (ADR 0001; ADR 0016 GR-027; ADR 0017 GR-036).
/// </summary>
public sealed class TheTwoWorkingHourClockTests
{
    // AC20.2 — the brief's worked example: a lead arriving at 21:30 on a Thursday is due at
    // 11:30 on Sunday. Thursday 2026-12-24 21:30 Dhaka is 15:30 UTC; Sunday 2026-12-27 11:30
    // Dhaka is 05:30 UTC.
    [Fact]
    public void a_lead_arriving_at_2130_on_a_thursday_is_due_at_1130_on_sunday()
    {
        var thursdayEvening = new DateTimeOffset(2026, 12, 24, 15, 30, 0, TimeSpan.Zero);

        var due = WorkClock.DueAt(thursdayEvening);

        due.Should().Be(new DateTimeOffset(2026, 12, 27, 5, 30, 0, TimeSpan.Zero));
    }

    // AC20.3 — Friday and Saturday give the deadline no hours: Friday 12:00 Dhaka (06:00 UTC)
    // cannot be due until Sunday 12:00 Dhaka (06:00 UTC), two hours into Sunday's shift.
    [Fact]
    public void a_deadline_across_a_friday_and_a_saturday_gets_no_shift_hours_from_either()
    {
        var fridayNoon = new DateTimeOffset(2026, 12, 25, 6, 0, 0, TimeSpan.Zero);

        var due = WorkClock.DueAt(fridayNoon);

        due.Should().Be(new DateTimeOffset(2026, 12, 27, 6, 0, 0, TimeSpan.Zero));
    }

    // AC20.4 — before the shift (03:00 UTC = 09:00 Dhaka) the clock starts at 04:00 UTC (10:00
    // Dhaka), so 2 hours later is 06:00 UTC (12:00 Dhaka).
    [Fact]
    public void time_outside_the_shift_does_not_count_towards_the_two_hours()
    {
        var beforeShift = new DateTimeOffset(2026, 12, 24, 3, 0, 0, TimeSpan.Zero);

        WorkClock.DueAt(beforeShift).Should().Be(new DateTimeOffset(2026, 12, 24, 6, 0, 0, TimeSpan.Zero));
    }

    // AC20.1 — inside the shift the clock simply adds the two hours.
    [Fact]
    public void a_lead_assigned_mid_shift_is_due_two_hours_later()
    {
        var midShift = new DateTimeOffset(2026, 12, 24, 6, 15, 0, TimeSpan.Zero);

        WorkClock.DueAt(midShift).Should().Be(new DateTimeOffset(2026, 12, 24, 8, 15, 0, TimeSpan.Zero));
    }

    // AC20.5 — judged in Dhaka time: 16:30 UTC is 22:30 Dhaka, after the shift, so the clock
    // starts again at 04:00 UTC on the next working day (Sunday, since 2026-12-24 is a Thursday).
    [Fact]
    public void an_instant_after_the_dhaka_shift_end_rolls_to_the_next_working_day()
    {
        var afterShift = new DateTimeOffset(2026, 12, 24, 16, 30, 0, TimeSpan.Zero);

        WorkClock.DueAt(afterShift).Should().Be(new DateTimeOffset(2026, 12, 27, 6, 0, 0, TimeSpan.Zero));
    }

    // The inverse the seed relies on places an arrival just past its 2-working-hour deadline.
    [Fact]
    public void subtract_walks_back_two_working_hours_to_the_assigning_instant()
    {
        var due = new DateTimeOffset(2026, 12, 27, 11, 30, 0, TimeSpan.Zero);

        WorkingHours.Subtract(due, WorkClock.Deadline)
            .Should().Be(new DateTimeOffset(2026, 12, 27, 9, 30, 0, TimeSpan.Zero));
        WorkingHours.Subtract(new DateTimeOffset(2026, 12, 24, 8, 15, 0, TimeSpan.Zero), WorkClock.Deadline)
            .Should().Be(new DateTimeOffset(2026, 12, 24, 6, 15, 0, TimeSpan.Zero));
    }

    // The elapsed working time reads the same clock (used by the first-contact speed).
    [Fact]
    public void elapsed_working_time_skips_the_weekend()
    {
        var from = new DateTimeOffset(2026, 12, 24, 15, 30, 0, TimeSpan.Zero);
        var to = new DateTimeOffset(2026, 12, 27, 5, 30, 0, TimeSpan.Zero);

        WorkingHours.Elapsed(from, to).Should().Be(TimeSpan.FromHours(2));
        WorkingHours.Elapsed(from, from).Should().Be(TimeSpan.Zero);
        WorkingHours.Elapsed(to, from).Should().Be(TimeSpan.Zero);
    }
}
