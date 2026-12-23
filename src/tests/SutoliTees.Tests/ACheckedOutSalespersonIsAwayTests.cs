using FluentAssertions;
using SutoliTees.Domain.Attendance;
using Xunit;

namespace SutoliTees.Tests;

public sealed class ACheckedOutSalespersonIsAwayTests
{
    private static readonly DateTimeOffset Morning = new(2027, 1, 10, 4, 0, 0, TimeSpan.Zero);

    // AC12.1
    [Fact]
    public void a_check_in_stores_the_moment_in_utc_whatever_offset_it_arrives_in()
    {
        var record = AttendanceRecord.CheckIn(Guid.NewGuid(), new DateTimeOffset(2027, 1, 10, 10, 0, 0, TimeSpan.FromHours(6)));

        record.CheckedInAt.Should().Be(Morning);
    }

    // AC12.3
    [Fact]
    public void a_person_who_has_checked_out_is_away_even_while_the_shift_runs()
    {
        var record = AttendanceRecord.CheckIn(Guid.NewGuid(), Morning);

        record.CheckOut(Morning.AddHours(1));

        record.IsOpen.Should().BeFalse();
    }

    // AC12.2
    [Fact]
    public void the_check_out_is_stored_on_the_same_record_as_the_check_in()
    {
        var record = AttendanceRecord.CheckIn(Guid.NewGuid(), Morning);
        var id = record.Id;

        record.CheckOut(Morning.AddHours(6));

        record.Id.Should().Be(id);
        record.CheckedOutAt.Should().Be(Morning.AddHours(6));
    }

    // AC12.1
    [Fact]
    public void a_person_who_has_not_checked_out_is_still_at_work()
    {
        AttendanceRecord.CheckIn(Guid.NewGuid(), Morning).IsOpen.Should().BeTrue();
    }
}
