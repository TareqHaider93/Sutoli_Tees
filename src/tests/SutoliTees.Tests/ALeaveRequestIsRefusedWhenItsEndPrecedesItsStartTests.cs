using FluentAssertions;
using SutoliTees.Common;
using SutoliTees.Domain.Leave;
using Xunit;

namespace SutoliTees.Tests;

public sealed class ALeaveRequestIsRefusedWhenItsEndPrecedesItsStartTests
{
    // AC10.4 — the end date earlier than the start is 422 naming the `end` field. Nothing is
    // stored: the factory throws before a LeaveRequest exists to save.
    [Fact]
    public void a_leave_request_ending_before_it_starts_is_refused_naming_end()
    {
        var create = () => LeaveRequest.Create(
            Guid.NewGuid(),
            new DateOnly(2027, 1, 7),
            new DateOnly(2027, 1, 3));

        var refusal = create.Should().Throw<ApiException>().Which;
        refusal.Status.Should().Be(422);
        refusal.Fields.Should().ContainSingle().Which.Field.Should().Be("end");
    }
}
