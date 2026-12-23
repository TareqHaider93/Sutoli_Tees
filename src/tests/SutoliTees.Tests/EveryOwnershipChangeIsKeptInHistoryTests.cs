using FluentAssertions;
using SutoliTees.Domain.Leads;
using Xunit;

namespace SutoliTees.Tests;

public sealed class EveryOwnershipChangeIsKeptInHistoryTests
{
    private static readonly Guid Karim = Guid.NewGuid();
    private static readonly Guid Salma = Guid.NewGuid();
    private static readonly DateTimeOffset Monday = new(2027, 1, 4, 5, 0, 0, TimeSpan.Zero);

    // AC8.1
    [Fact]
    public void a_new_lead_records_its_first_owner_and_the_moment()
    {
        var lead = NewLeadFor(Karim);

        lead.History.Should().ContainSingle().Which.Should().BeEquivalentTo(new { OwnerEmployeeId = Karim, ChangedAt = Monday });
    }

    // AC8.2
    [Fact]
    public void a_move_to_another_salesperson_adds_a_row_and_keeps_the_first()
    {
        var lead = NewLeadFor(Karim);

        lead.AssignTo(Salma, Monday.AddHours(2));

        lead.History.Select(h => h.OwnerEmployeeId).Should().Equal(Karim, Salma);
        lead.OwnerEmployeeId.Should().Be(Salma);
    }

    // AC8.4
    [Fact]
    public void the_moment_of_a_change_is_stored_in_utc()
    {
        var lead = NewLeadFor(Karim);
        var elevenInDhaka = new DateTimeOffset(2027, 1, 4, 11, 0, 0, TimeSpan.FromHours(6));

        lead.AssignTo(Salma, elevenInDhaka);

        lead.History[^1].ChangedAt.Offset.Should().Be(TimeSpan.Zero);
        lead.History[^1].ChangedAt.Should().Be(elevenInDhaka);
    }

    // Model ruling 2026-12-23: assigning a lead to its current owner is not a change.
    [Fact]
    public void assigning_a_lead_to_its_current_owner_adds_no_row()
    {
        var lead = NewLeadFor(Karim);

        lead.AssignTo(Karim, Monday.AddHours(2));

        lead.History.Should().ContainSingle();
    }

    private static Lead NewLeadFor(Guid owner) =>
        Lead.Create(Guid.NewGuid(), owner, 300, "M, L, XL", "white, black", new DateOnly(2027, 1, 14), Monday);
}
