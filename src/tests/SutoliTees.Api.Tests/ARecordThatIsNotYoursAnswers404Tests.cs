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
/// SQLite is enough here: the scope rule is a WHERE clause, with no Unicode column or lock for
/// SQLite to hide. Each test gets its own in-memory database.
/// </summary>
public sealed class ARecordThatIsNotYoursAnswers404Tests : IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private Employee _karim = null!;
    private Employee _salma = null!;
    private Customer _customer = null!;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        await using var db = NewContext();
        await db.Database.EnsureCreatedAsync();

        _karim = Employee.Create("Karim", Roles.Salesperson, isSenior: true, login: "karim");
        _salma = Employee.Create("Salma", Roles.Salesperson, isSenior: false, login: "salma");
        _customer = Customer.Create("Dhaka Garments Ltd");
        await new EmployeeRepository(db).AddAsync(_karim);
        await new EmployeeRepository(db).AddAsync(_salma);
        await new CustomerRepository(db).AddAsync(_customer);
    }

    public Task DisposeAsync() => _connection.DisposeAsync().AsTask();

    // AC4.1
    [Fact]
    public async Task another_salespersons_lead_answers_404()
    {
        var karimsLead = await AddLeadOwnedByAsync(_karim);

        var refusal = await AskAsync(karimsLead.Id, _salma);

        refusal.Status.Should().Be(404);
    }

    // AC4.2
    [Fact]
    public async Task a_missing_lead_and_another_salespersons_lead_answer_identically()
    {
        var karimsLead = await AddLeadOwnedByAsync(_karim);

        var notYours = await AskAsync(karimsLead.Id, _salma);
        var missing = await AskAsync(Guid.NewGuid(), _salma);

        notYours.Status.Should().Be(missing.Status);
        notYours.Fields.Should().BeEquivalentTo(missing.Fields);
    }

    // AC4.4
    [Fact]
    public async Task a_salespersons_list_holds_only_their_own_leads()
    {
        var first = await AddLeadOwnedByAsync(_karim);
        var second = await AddLeadOwnedByAsync(_karim);
        await AddLeadOwnedByAsync(_salma);

        await using var db = NewContext();
        var page = await new LeadRepository(db).ListVisibleAsync(Caller.Of(_karim), PageQuery.From(null, null, null));

        page.Items.Select(l => l.Id).Should().BeEquivalentTo([first.Id, second.Id]);
        page.Total.Should().Be(2);
    }

    private SutoliTeesDbContext NewContext() =>
        new(new DbContextOptionsBuilder<SutoliTeesDbContext>().UseSqlite(_connection).Options);

    private async Task<Lead> AddLeadOwnedByAsync(Employee owner)
    {
        var lead = Lead.Create(_customer.Id, owner.Id, 300, "M, L", "white", new DateOnly(2027, 1, 14), DateTimeOffset.UnixEpoch);
        await using var db = NewContext();
        await new LeadRepository(db).AddAsync(lead);
        return lead;
    }

    private async Task<ApiException> AskAsync(Guid leadId, Employee caller)
    {
        await using var db = NewContext();
        var ask = () => new LeadRepository(db).GetVisibleAsync(leadId, Caller.Of(caller));
        return (await ask.Should().ThrowAsync<ApiException>()).Which;
    }
}
