using FluentAssertions;
using SutoliTees.Domain.Leave;
using Xunit;

namespace SutoliTees.Tests;

public sealed class LeaveIsCountedInWorkingDaysTests
{
    // AC11.1
    [Fact]
    public void a_request_covering_friday_and_saturday_counts_neither()
    {
        // 2027-01-08 is a Friday and 2027-01-09 a Saturday.
        WorkingDays.Count(new DateOnly(2027, 1, 8), new DateOnly(2027, 1, 9)).Should().Be(0);
    }

    // AC11.1
    [Fact]
    public void a_request_spanning_the_weekend_counts_only_the_working_days()
    {
        // Thursday 7th to Sunday 10th: Thursday and Sunday count, Friday and Saturday do not.
        WorkingDays.Count(new DateOnly(2027, 1, 7), new DateOnly(2027, 1, 10)).Should().Be(2);
    }

    // AC11.2
    [Fact]
    public void a_request_covering_only_working_days_counts_each_once()
    {
        // Sunday 10th to Thursday 14th is five working days with no weekend inside.
        WorkingDays.Count(new DateOnly(2027, 1, 10), new DateOnly(2027, 1, 14)).Should().Be(5);
    }

    // AC11.2
    [Fact]
    public void a_request_for_one_working_day_counts_one()
    {
        WorkingDays.Count(new DateOnly(2027, 1, 10), new DateOnly(2027, 1, 10)).Should().Be(1);
    }

    // AC10.1
    [Fact]
    public void a_new_request_is_pending_and_carries_its_working_day_count()
    {
        var request = LeaveRequest.Create(Guid.NewGuid(), new DateOnly(2027, 1, 7), new DateOnly(2027, 1, 10));

        request.Should().BeEquivalentTo(new { Status = LeaveStatus.Pending, WorkingDayCount = 2 });
    }
}
