using FluentAssertions;
using SutoliTees.Common;
using SutoliTees.Domain.Customers;
using Xunit;

namespace SutoliTees.Tests;

public sealed class ACustomerHasANameTests
{
    // Ruling 2026-12-23, bolt 001 pass 2: a customer's name is required.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void a_customer_with_no_name_is_refused_naming_the_name_field(string? name)
    {
        var create = () => Customer.Create(name);

        var refusal = create.Should().Throw<ApiException>().Which;
        refusal.Status.Should().Be(422);
        refusal.Fields.Should().ContainSingle().Which.Should().BeEquivalentTo(new { Field = "name", Code = "required" });
    }
}
