using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Data;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Customers;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// SQLite is enough for the scope: it is a WHERE clause over the caller's leads. The Bangla
/// matching itself is proven on SQL Server, in <see cref="ANameInBanglaSavesAndSearchesTests"/>.
/// </summary>
public sealed class SearchingCustomersTests : IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly Employee _karim = Employee.Create("Karim", Roles.Salesperson, isSenior: true, login: "karim");
    private readonly Employee _salma = Employee.Create("Salma", Roles.Salesperson, isSenior: false, login: "salma");

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        await using var db = NewContext();
        await db.Database.EnsureCreatedAsync();
        await new EmployeeRepository(db).AddAsync(_karim);
        await new EmployeeRepository(db).AddAsync(_salma);
    }

    public Task DisposeAsync() => _connection.DisposeAsync().AsTask();

    // Ruling 2026-12-23: a person sees a customer through the leads they own.
    [Fact]
    public async Task a_search_finds_only_customers_of_the_callers_own_leads()
    {
        await AddCustomerWithLeadAsync("Dhaka Garments Ltd", _karim);
        await AddCustomerWithLeadAsync("Dhaka Prints", _salma);

        await using var db = NewContext();
        var page = await new CustomerRepository(db).SearchAsync("Dhaka", Caller.Of(_karim), PageQuery.From(null, null, null));

        page.Items.Select(c => c.Name).Should().Equal("Dhaka Garments Ltd");
    }

    // Model, 2026-12-23: a search for nothing is not a search.
    [Fact]
    public async Task a_blank_search_is_refused()
    {
        await using var db = NewContext();

        var search = () => new CustomerRepository(db).SearchAsync("   ", Caller.Of(_karim), PageQuery.From(null, null, null));

        var refusal = (await search.Should().ThrowAsync<ApiException>()).Which;
        refusal.Status.Should().Be(422);
        refusal.Fields.Should().ContainSingle().Which.Field.Should().Be("search");
    }

    private SutoliTeesDbContext NewContext() =>
        new(new DbContextOptionsBuilder<SutoliTeesDbContext>().UseSqlite(_connection).Options);

    private async Task AddCustomerWithLeadAsync(string name, Employee owner)
    {
        await using var db = NewContext();
        var customer = Customer.Create(name);
        await new CustomerRepository(db).AddAsync(customer);
        await new LeadRepository(db).AddAsync(
            Lead.Create(customer.Id, owner.Id, 300, "M, L", "white", new DateOnly(2027, 1, 14), DateTimeOffset.UnixEpoch));
    }
}
