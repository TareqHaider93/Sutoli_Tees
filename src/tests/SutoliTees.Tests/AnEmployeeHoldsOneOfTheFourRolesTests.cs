using FluentAssertions;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Domain.Employees;
using Xunit;

namespace SutoliTees.Tests;

public sealed class AnEmployeeHoldsOneOfTheFourRolesTests
{
    // AC1.3
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void an_employee_with_no_role_is_refused_naming_the_role_field(string? role)
    {
        var create = () => Employee.Create("Rahim", role, isSenior: false, login: "rahim");

        var refusal = create.Should().Throw<ApiException>().Which;
        refusal.Status.Should().Be(422);
        refusal.Fields.Should().ContainSingle().Which.Should().BeEquivalentTo(new { Field = "role", Code = "required" });
    }

    // AC1.4
    [Theory]
    [InlineData("Sales Manager")]
    [InlineData("senior salesperson")]
    public void an_employee_with_a_role_outside_the_four_is_refused_naming_the_role_field(string role)
    {
        var create = () => Employee.Create("Rahim", role, isSenior: false, login: "rahim");

        var refusal = create.Should().Throw<ApiException>().Which;
        refusal.Status.Should().Be(422);
        refusal.Fields.Should().ContainSingle().Which.Field.Should().Be("role");
    }

    // AC1.1
    [Theory]
    [InlineData(Roles.Owner)]
    [InlineData(Roles.SalesManager)]
    [InlineData(Roles.Salesperson)]
    [InlineData(Roles.Operator)]
    public void each_of_the_four_roles_is_accepted(string role)
    {
        var employee = Employee.Create("Rahim", role, isSenior: false, login: "rahim");

        employee.Role.Should().Be(role);
    }
}
