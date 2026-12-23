using FluentAssertions;
using SutoliTees.Common;
using SutoliTees.Domain.Leads;
using Xunit;

namespace SutoliTees.Tests;

public sealed class ALeadCannotBeLostWithoutAReasonTests
{
    private static readonly DateTimeOffset Monday = new(2027, 1, 4, 5, 0, 0, TimeSpan.Zero);

    // AC7.1
    [Fact]
    public void a_lead_moved_to_lost_with_a_reason_is_lost_and_keeps_the_reason()
    {
        var lead = ContactedLead();

        lead.MoveTo(Stages.Lost, "Chose a cheaper printer", Monday);

        lead.Should().BeEquivalentTo(new { Stage = Stages.Lost, LostReason = "Chose a cheaper printer" });
    }

    // AC7.2
    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void a_move_to_lost_without_a_reason_is_refused_and_the_lead_is_unchanged(string? reason)
    {
        var lead = ContactedLead();

        var move = () => lead.MoveTo(Stages.Lost, reason, Monday);

        var refusal = move.Should().Throw<ApiException>().Which;
        refusal.Status.Should().Be(422);
        refusal.Fields.Should().ContainSingle().Which.Field.Should().Be("reason");
        lead.Should().BeEquivalentTo(new { Stage = Stages.Contacted });
    }

    // AC7.4
    [Fact]
    public void a_move_to_another_stage_needs_no_reason()
    {
        var lead = ContactedLead();

        lead.MoveTo(Stages.Quotation, null, Monday);

        lead.Should().BeEquivalentTo(new { Stage = Stages.Quotation });
    }

    // Model ruling 2026-12-23: leaving lost drops the reason, and a reason sent with another
    // stage is not stored.
    [Fact]
    public void a_lead_that_is_not_lost_carries_no_reason()
    {
        var lead = ContactedLead();
        lead.MoveTo(Stages.Lost, "Chose a cheaper printer", Monday);

        lead.MoveTo(Stages.Quotation, "Came back for a quote", Monday.AddDays(2));

        lead.LostReason.Should().BeNull();
    }

    private static Lead ContactedLead()
    {
        var lead = Lead.Create(Guid.NewGuid(), Guid.NewGuid(), 300, "M, L, XL", "white, black", new DateOnly(2027, 1, 14), Monday);
        lead.MoveTo(Stages.Contacted, null, Monday);
        return lead;
    }
}
