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

        lead.MoveTo(Stages.Lost, "Chose a cheaper printer", null, Monday);

        lead.Should().BeEquivalentTo(new { Stage = Stages.Lost, LostReason = "Chose a cheaper printer" });
    }

    // AC7.2
    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void a_move_to_lost_without_a_reason_is_refused_and_the_lead_is_unchanged(string? reason)
    {
        var lead = ContactedLead();

        var move = () => lead.MoveTo(Stages.Lost, reason, null, Monday);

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

        lead.MoveTo(Stages.Quotation, null, null, Monday);

        lead.Should().BeEquivalentTo(new { Stage = Stages.Quotation });
    }

    // GR-087 (ADR 0021): a closed lead refuses every move, so the reason-dropping path
    // (leaving lost back to an open stage) is unreachable and a lost reason is never cleared.
    // Replaces the committed a_lead_that_is_not_lost_carries_no_reason, which moved lost -> quotation.
    [Theory]
    [InlineData(Stages.Won)]
    [InlineData(Stages.Lost)]
    public void a_closed_lead_refuses_every_move(string closed)
    {
        foreach (var to in Stages.All)
        {
            var lead = ClosedLead(closed);

            var move = () => lead.MoveTo(to, "Chose a cheaper printer", 500000m, Monday.AddDays(1));

            var refusal = move.Should().Throw<ApiException>().Which;
            refusal.Status.Should().Be(422);
            var field = refusal.Fields.Should().ContainSingle().Which;
            field.Field.Should().Be("stage");
            field.Code.Should().Be("not_allowed");
            var stage = lead.Stage;
            stage.Should().Be(closed);
            if (closed == Stages.Lost)
            {
                // The reason-dropping path is unreachable: lost keeps its reason.
                lead.LostReason.Should().Be("Chose a cheaper printer");
            }
            else
            {
                lead.LostReason.Should().BeNull();
            }
        }
    }

    private static Lead ContactedLead()
    {
        var lead = NewLead();
        lead.MoveTo(Stages.Contacted, null, null, Monday);
        return lead;
    }

    private static Lead ClosedLead(string closed)
    {
        var lead = ContactedLead();
        if (closed == Stages.Won)
        {
            lead.MoveTo(Stages.Quotation, null, null, Monday);
            lead.MoveTo(Stages.Won, null, 500000m, Monday);
        }
        else
        {
            lead.MoveTo(Stages.Lost, "Chose a cheaper printer", null, Monday);
        }

        return lead;
    }

    private static Lead NewLead() =>
        Lead.Create(Guid.NewGuid(), Guid.NewGuid(), 300, "M, L, XL", "white, black", new DateOnly(2027, 1, 14), Monday);
}
