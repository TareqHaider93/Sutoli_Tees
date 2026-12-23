using System.Globalization;
using FluentAssertions;
using SutoliTees.Domain.Leave;
using Xunit;

namespace SutoliTees.Tests;

/// <summary>
/// ADR 0001: Friday and Saturday are the weekend; Sunday is a working day. Leave is counted in
/// working days over the Dhaka calendar dates the request names.
/// </summary>
public sealed class LeaveIsCountedInWorkingDaysTests
{
    // AC11.1 — Friday 2027-01-01 and Saturday 2027-01-02 are the weekend; Sunday 2027-01-03 is a
    // working day, so the Thursday-to-Sunday request counts Thursday and Sunday only.
    [Theory]
    [InlineData("2027-01-01", "2027-01-02", 0)]
    [InlineData("2026-12-31", "2027-01-03", 2)]
    public void a_leave_request_covering_a_friday_and_a_saturday_counts_neither(
        string start, string end, int workingDays)
    {
        var request = LeaveRequest.Create(Guid.NewGuid(), Day(start), Day(end));

        request.WorkingDays.Should().Be(workingDays);
    }

    // AC11.2 — Sunday 2027-01-03 to Thursday 2027-01-07 is five working days, each counted once.
    [Fact]
    public void a_leave_request_covering_only_working_days_counts_each_once()
    {
        var request = LeaveRequest.Create(Guid.NewGuid(), new DateOnly(2027, 1, 3), new DateOnly(2027, 1, 7));

        request.WorkingDays.Should().Be(5);
    }

    private static DateOnly Day(string raw) =>
        DateOnly.ParseExact(raw, "yyyy-MM-dd", CultureInfo.InvariantCulture);
}
