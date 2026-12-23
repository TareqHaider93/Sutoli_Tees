using FluentAssertions;
using SutoliTees.Common;
using SutoliTees.Domain.Leave;
using Xunit;

namespace SutoliTees.Tests;

public sealed class ALeaveRequestWithAnEndBeforeItsStartTests
{
    // AC10.4
    [Fact]
    public void an_end_earlier_than_the_start_is_refused_naming_the_end_field()
    {
        var create = () => LeaveRequest.Create(
            Guid.NewGuid(),
            new DateOnly(2027, 1, 14),
            new DateOnly(2027, 1, 10));

        var refusal = create.Should().Throw<ApiException>().Which;
        refusal.Status.Should().Be(422);
        refusal.Fields.Should().ContainSingle().Which.Field.Should().Be("end");
    }

    // AC10.4
    [Fact]
    public void a_missing_start_and_end_are_both_named_in_one_answer()
    {
        var create = () => LeaveRequest.Create(Guid.NewGuid(), null, null);

        var refusal = create.Should().Throw<ApiException>().Which;
        refusal.Status.Should().Be(422);
        refusal.Fields.Select(f => f.Field).Should().BeEquivalentTo(["start", "end"]);
    }

    // AC10.4
    [Fact]
    public void an_end_on_the_start_day_is_accepted()
    {
        var request = LeaveRequest.Create(Guid.NewGuid(), new DateOnly(2027, 1, 10), new DateOnly(2027, 1, 10));

        request.WorkingDayCount.Should().Be(1);
    }
}
