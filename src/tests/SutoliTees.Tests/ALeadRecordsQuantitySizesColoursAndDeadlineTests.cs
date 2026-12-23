using FluentAssertions;
using SutoliTees.Common;
using SutoliTees.Domain.Leads;
using Xunit;

namespace SutoliTees.Tests;

public sealed class ALeadRecordsQuantitySizesColoursAndDeadlineTests
{
    private static readonly Guid Customer = Guid.NewGuid();
    private static readonly Guid Owner = Guid.NewGuid();
    private static readonly DateOnly Deadline = new(2027, 1, 14);

    // AC5.3
    [Fact]
    public void a_lead_without_a_quantity_is_refused_naming_quantity()
    {
        var create = () => Lead.Create(Customer, Owner, null, "M, L, XL", "white, black", Deadline, DateTimeOffset.UnixEpoch);

        RefusedNaming(create, "quantity");
    }

    // AC5.4
    [Fact]
    public void a_lead_without_a_deadline_is_refused_naming_deadline()
    {
        var create = () => Lead.Create(Customer, Owner, 300, "M, L, XL", "white, black", null, DateTimeOffset.UnixEpoch);

        RefusedNaming(create, "deadline");
    }

    // AC5.1: a lead names a customer.
    [Fact]
    public void a_lead_without_a_customer_is_refused_naming_customerId()
    {
        var create = () => Lead.Create(Guid.Empty, Owner, 300, "M, L, XL", "white, black", Deadline, DateTimeOffset.UnixEpoch);

        RefusedNaming(create, "customerId");
    }

    // Ruling GR-055, 2026-12-23: sizes and colours are each a required free-text field.
    [Theory]
    [InlineData("   ", "white, black", "sizes")]
    [InlineData("M, L, XL", "", "colours")]
    public void a_lead_without_sizes_or_colours_is_refused_naming_the_field(string sizes, string colours, string field)
    {
        var create = () => Lead.Create(Customer, Owner, 300, sizes, colours, Deadline, DateTimeOffset.UnixEpoch);

        RefusedNaming(create, field);
    }

    private static void RefusedNaming(Func<Lead> create, string field)
    {
        var refusal = create.Should().Throw<ApiException>().Which;
        refusal.Status.Should().Be(422);
        refusal.Fields.Should().ContainSingle().Which.Should().BeEquivalentTo(new { Field = field, Code = "required" });
    }
}
