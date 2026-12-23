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
    [InlineData("contacted", "quotation")]
    [InlineData("quotation", "won")]
    public void a_lead_moves_forward_to_the_next_stage(string from, string to)
    {
        var lead = NewLead();
        lead.MoveTo(from, null, Monday);

        lead.MoveTo(to, null, Monday);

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

        var move = () => lead.MoveTo(outside, null, Monday);

        var refusal = move.Should().Throw<ApiException>().Which;
        refusal.Status.Should().Be(422);
        refusal.Fields.Should().ContainSingle().Which.Field.Should().Be("stage");
        lead.Should().BeEquivalentTo(new { Stage = Stages.New });
    }

    // AC6.5
    [Fact]
    public void the_first_move_to_contacted_records_the_moment_and_a_later_one_keeps_it()
    {
        var lead = NewLead();

        lead.MoveTo(Stages.Contacted, null, Monday);
        lead.MoveTo(Stages.Quotation, null, Monday.AddHours(3));
        lead.MoveTo(Stages.Contacted, null, Monday.AddDays(1));

        lead.FirstContactedAt.Should().Be(Monday);
    }

    private static Lead NewLead() =>
        Lead.Create(Guid.NewGuid(), Guid.NewGuid(), 300, "M, L, XL", "white, black", new DateOnly(2027, 1, 14), Monday);
}
