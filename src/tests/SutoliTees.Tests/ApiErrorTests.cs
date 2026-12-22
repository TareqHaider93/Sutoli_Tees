using FluentAssertions;
using SutoliTees.Common;
using Xunit;

namespace SutoliTees.Tests;

/// <summary>
/// instructions.md §Build item 8: answer with a clear error — 422 naming the bad fields, or
/// 401, 403, 404, 409. Never a crash or a stack trace.
/// </summary>
public sealed class ApiErrorTests
{
    [Fact]
    public void unprocessable_is_422_and_names_the_field()
    {
        var error = ApiException.Unprocessable("customer", "required", "A customer is required.");

        error.Status.Should().Be(422);
        error.Fields.Should().ContainSingle()
            .Which.Should().BeEquivalentTo(new ApiErrorField("customer", "required", "A customer is required."));
    }

    [Fact]
    public void conflict_is_409()
    {
        ApiException.Conflict("lead", "already_assigned", "The lead already has an owner.").Status.Should().Be(409);
    }

    [Fact]
    public void not_found_is_404_and_never_403()
    {
        // ADR-0003: another person's record answers 404, so the response does not reveal that it
        // exists. The 403 in the status list is for a role that may not take an action at all,
        // not for a record that is out of scope.
        ApiException.NotFound("lead", "not_found", "No such lead.").Status.Should().Be(404);
    }

    [Fact]
    public void a_multi_field_error_carries_every_field()
    {
        var error = new ApiException(422, [
            new ApiErrorField("customer", "required", "A customer is required."),
            new ApiErrorField("quantity", "out_of_range", "Quantity must be positive."),
        ]);

        error.Fields.Should().HaveCount(2);
        error.Fields.Select(f => f.Field).Should().BeEquivalentTo(["customer", "quantity"]);
    }

    [Fact]
    public void the_message_of_a_multi_field_error_is_the_first_one()
    {
        var error = new ApiException(422, [
            new ApiErrorField("customer", "required", "A customer is required."),
            new ApiErrorField("quantity", "out_of_range", "Quantity must be positive."),
        ]);

        error.Message.Should().Be("A customer is required.");
    }
}
