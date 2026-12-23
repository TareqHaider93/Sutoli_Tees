using FluentAssertions;
using SutoliTees.Common;
using SutoliTees.Domain.Leads;
using Xunit;

namespace SutoliTees.Tests;

public sealed class ALeadRecordsItsAmountAndFollowUpTests
{
    private static readonly DateTimeOffset Monday = new(2027, 1, 4, 5, 0, 0, TimeSpan.Zero);

    // GR-056 (ADR 0019): a move to won with no amount, on the request or the lead, is refused
    // naming amount, and the lead stays in quotation.
    [Fact]
    public void a_move_to_won_without_an_amount_is_refused_naming_amount()
    {
        var lead = QuotationLead();

        var move = () => lead.MoveTo(Stages.Won, null, null, Monday);

        var refusal = move.Should().Throw<ApiException>().Which;
        refusal.Status.Should().Be(422);
        var field = refusal.Fields.Should().ContainSingle().Which;
        field.Field.Should().Be("amount");
        field.Code.Should().Be("required");
        var stage = lead.Stage;
        stage.Should().Be(Stages.Quotation);
        lead.Amount.Should().BeNull();
    }

    // GR-056 (ADR 0019)
    [Fact]
    public void a_move_to_won_with_an_amount_is_won()
    {
        var lead = QuotationLead();

        lead.MoveTo(Stages.Won, null, 500000.00m, Monday);

        lead.Should().BeEquivalentTo(new { Stage = Stages.Won, Amount = (decimal?)500000.00m });
    }

    // GR-056 (ADR 0019): a lost move needs no amount.
    [Fact]
    public void a_move_to_lost_needs_no_amount()
    {
        var lead = QuotationLead();

        lead.MoveTo(Stages.Lost, "Chose a cheaper printer", null, Monday);

        lead.Should().BeEquivalentTo(new { Stage = Stages.Lost, Amount = (decimal?)null });
    }

    // GR-067 (ADR 0020): a new lead carries no follow-up date; the column has no default.
    [Fact]
    public void a_new_lead_carries_no_follow_up_date_by_default()
    {
        var lead = Lead.Create(Guid.NewGuid(), Guid.NewGuid(), 300, "M, L, XL", "white, black", new DateOnly(2027, 1, 14), Monday);

        lead.Should().BeEquivalentTo(new { Stage = Stages.New, NextFollowUpDate = (DateOnly?)null });
    }

    private static Lead QuotationLead()
    {
        var lead = Lead.Create(Guid.NewGuid(), Guid.NewGuid(), 300, "M, L, XL", "white, black", new DateOnly(2027, 1, 14), Monday);
        lead.MoveTo(Stages.Contacted, null, null, Monday);
        lead.MoveTo(Stages.Quotation, null, null, Monday);
        return lead;
    }
}
