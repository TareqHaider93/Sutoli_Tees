using FluentAssertions;
using SutoliTees.Domain.Leave;
using Xunit;

namespace SutoliTees.Tests;

public sealed class OnlyApprovedLeaveMakesAPersonAbsentTests
{
    // AC11.3
    [Fact]
    public void a_pending_request_does_not_make_the_person_absent()
    {
        LeaveRequest.Create(Guid.NewGuid(), new DateOnly(2027, 1, 10), new DateOnly(2027, 1, 14))
            .MakesPersonAbsent.Should().BeFalse();
    }

    // AC11.6
    [Fact]
    public void an_approved_request_makes_the_person_absent()
    {
        var request = LeaveRequest.Create(Guid.NewGuid(), new DateOnly(2027, 1, 10), new DateOnly(2027, 1, 14));

        request.Approve();

        request.MakesPersonAbsent.Should().BeTrue();
    }

    // AC11.4 and AC11.5 are proved through the roster in
    // SutoliTees.Api.Tests.TheRosterRefusesAnImpossibleEntryTests: no endpoint writes `refused` or
    // `cancelled` yet, because the scope guard refuses `/refuse` and `/cancel` and has no skip
    // flag, so those two states are reached only by storing them.
}
