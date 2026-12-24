using FluentAssertions;
using SutoliTees.Common;
using SutoliTees.Domain.Leads;
using Xunit;

namespace SutoliTees.Tests;

/// <summary>
/// ADR 0025: the lead's two moments — <c>created_at</c> (GR-039 tie-break) and
/// <c>stage_changed_at</c> (GR-029 month attribution) — are UTC instants set in code.
/// </summary>
public sealed class ALeadRecordsItsMomentsTests
{
    private static readonly DateTimeOffset Monday = new(2027, 1, 4, 5, 0, 0, TimeSpan.Zero);

    [Fact]
    public void a_new_lead_starts_with_both_moments_at_its_creation_instant()
    {
        var lead = NewLead(Monday);

        lead.CreatedAt.Should().Be(Monday);
        lead.StageChangedAt.Should().Be(Monday);
    }

    [Fact]
    public void a_move_sets_the_stage_changed_moment_and_leaves_created_at_alone()
    {
        var lead = NewLead(Monday);

        lead.MoveTo(Stages.Contacted, null, null, Monday.AddHours(2));

        lead.CreatedAt.Should().Be(Monday);
        lead.StageChangedAt.Should().Be(Monday.AddHours(2));
    }

    [Fact]
    public void both_moments_are_stored_in_utc()
    {
        var elevenInDhaka = new DateTimeOffset(2027, 1, 4, 11, 0, 0, TimeSpan.FromHours(6));
        var lead = NewLead(elevenInDhaka);

        lead.CreatedAt.Offset.Should().Be(TimeSpan.Zero);
        lead.StageChangedAt.Offset.Should().Be(TimeSpan.Zero);
        lead.CreatedAt.Should().Be(elevenInDhaka);
    }

    // ADR 0025: a quantity below 1 answers 422 naming quantity with code out_of_range.
    [Fact]
    public void a_quantity_below_one_is_refused_naming_quantity_with_out_of_range()
    {
        var create = () => Lead.Create(Guid.NewGuid(), null, 0, "M, L, XL", "white, black", new DateOnly(2027, 1, 14), Monday);

        var refusal = create.Should().Throw<ApiException>().Which;
        refusal.Status.Should().Be(422);
        refusal.Fields.Should().ContainSingle().Which.Should().BeEquivalentTo(new { Field = "quantity", Code = "out_of_range" });
    }

    private static Lead NewLead(DateTimeOffset now) =>
        Lead.Create(Guid.NewGuid(), null, 300, "M, L, XL", "white, black", new DateOnly(2027, 1, 14), now);
}
