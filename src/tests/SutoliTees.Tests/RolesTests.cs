using FluentAssertions;
using SutoliTees.Auth;
using Xunit;

namespace SutoliTees.Tests;

/// <summary>
/// The brief names exactly four roles: owner, sales manager, salesperson, operator. No role may
/// be added or renamed without a ruling.
/// </summary>
public sealed class RolesTests
{
    [Fact]
    public void there_are_exactly_four_roles()
    {
        Roles.All.Should().HaveCount(4);
    }

    [Fact]
    public void the_role_names_are_the_briefs_own_spellings()
    {
        // "sales manager" is two words and lower case, as the brief writes it. A test that
        // passes only because the code and the test agree on a spelling neither of them got
        // from the source is not a test.
        Roles.All.Should().BeEquivalentTo(["owner", "sales manager", "salesperson", "operator"]);
    }

    [Fact]
    public void the_role_constants_match_the_list()
    {
        Roles.All.Should().Contain([Roles.Owner, Roles.SalesManager, Roles.Salesperson, Roles.Operator]);
    }
}
