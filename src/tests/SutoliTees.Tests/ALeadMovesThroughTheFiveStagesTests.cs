using FluentAssertions;
using SutoliTees.Common;
using SutoliTees.Domain.Leads;
using Xunit;

namespace SutoliTees.Tests;

public sealed class ALeadMovesThroughTheFiveStagesTests
{
    private static readonly DateTimeOffset Monday = new(2027, 1, 4, 5, 0, 0, TimeSpan.Zero);

    // AC6.2, AC6.3
    [Theory]
    [InlineData(Stages.Contacted, Stages.Quotation)]
    [InlineData(Stages.Quotation, Stages.Won)]
    public void a_lead_moves_forward_to_the_next_stage(string from, string to)
    {
        var lead = LeadIn(from);

        lead.MoveTo(to, null, to == Stages.Won ? 500000m : (decimal?)null, Monday);

        lead.Should().BeEquivalentTo(new { Stage = to });
    }

    // AC6.4
    [Theory]
    [InlineData("Contacted")]
    [InlineData("closed")]
    [InlineData("")]
    public void a_stage_outside_the_five_is_refused_and_the_lead_is_unchanged(string outside)
    {
        var lead = NewLead();

        var move = () => lead.MoveTo(outside, null, null, Monday);

        var refusal = move.Should().Throw<ApiException>().Which;
        refusal.Status.Should().Be(422);
        refusal.Fields.Should().ContainSingle().Which.Field.Should().Be("stage");
        lead.Should().BeEquivalentTo(new { Stage = Stages.New });
    }

    // AC6.5 (ADR 0021: a lead reaches quotation only through contacted, and no move goes back,
    // so the first move to contacted is the only one and every later move keeps it).
    [Fact]
    public void the_first_move_to_contacted_records_the_moment_and_a_later_one_keeps_it()
    {
        var lead = NewLead();

        lead.MoveTo(Stages.Contacted, null, null, Monday);
        lead.MoveTo(Stages.Quotation, null, null, Monday.AddHours(3));

        lead.FirstContactedAt.Should().Be(Monday);
    }

    // GR-087 (ADR 0021): forward only — a skip, a backward move or leaving a closed stage is
    // refused 422 naming stage, and the lead is unchanged.
    [Theory]
    [InlineData(Stages.New, Stages.Quotation)]
    [InlineData(Stages.Quotation, Stages.Contacted)]
    [InlineData(Stages.Won, Stages.Quotation)]
    [InlineData(Stages.Lost, Stages.Contacted)]
    public void a_lead_cannot_skip_a_stage_or_move_back(string from, string to)
    {
        var lead = LeadIn(from);

        var move = () => lead.MoveTo(to, "A reason", 500000m, Monday.AddDays(1));

        var refusal = move.Should().Throw<ApiException>().Which;
        refusal.Status.Should().Be(422);
        var field = refusal.Fields.Should().ContainSingle().Which;
        field.Field.Should().Be("stage");
        field.Code.Should().Be("not_allowed");
        lead.Should().BeEquivalentTo(new { Stage = from });
    }

    private static Lead LeadIn(string stage)
    {
        var lead = NewLead();
        if (stage == Stages.New)
        {
            return lead;
        }

        lead.MoveTo(Stages.Contacted, null, null, Monday);
        if (stage == Stages.Contacted)
        {
            return lead;
        }

        if (stage == Stages.Lost)
        {
            // Lost from an open stage: a closed lead never moves again (GR-087, ADR 0021).
            lead.MoveTo(Stages.Lost, "Chose a cheaper printer", null, Monday);
            return lead;
        }

        lead.MoveTo(Stages.Quotation, null, null, Monday);
        if (stage == Stages.Quotation)
        {
            return lead;
        }

        lead.MoveTo(Stages.Won, null, 500000m, Monday);
        return lead;
    }

    private static Lead NewLead() =>
        Lead.Create(Guid.NewGuid(), Guid.NewGuid(), 300, "M, L, XL", "white, black", new DateOnly(2027, 1, 14), Monday);
}
