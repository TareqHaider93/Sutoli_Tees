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
    private Employee _manager = null!;
    private Employee _owner = null!;
    private Employee _karim = null!;
    private Employee _salma = null!;
    private Customer _customer = null!;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        await using var db = NewContext();
        await db.Database.EnsureCreatedAsync();

        // ADR 0012: a manager's team is the employees whose manager column names them. Karim is in
        // this manager's team; Salma has no manager, so she is in no team.
        _manager = Employee.Create("Rina", Roles.SalesManager, isSenior: true, login: "rina");
        _owner = Employee.Create("Tareq", Roles.Owner, isSenior: true, login: "tareq");
        var employees = new EmployeeRepository(db);
        await employees.AddAsync(_manager);
        await employees.AddAsync(_owner);

        _karim = Employee.Create("Karim", Roles.Salesperson, isSenior: true, login: "karim", managerEmployeeId: _manager.Id);
        _salma = Employee.Create("Salma", Roles.Salesperson, isSenior: false, login: "salma");
        _customer = Customer.Create("Dhaka Garments Ltd");
        await employees.AddAsync(_karim);
        await employees.AddAsync(_salma);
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

    // GR-021 / ADR 0012 (pass 5 scope test; there is no GET /leads route, so through the list
    // query): a sales manager sees their team's leads and not a lead outside the team; the
    // owner sees every lead; a salesperson sees every lead of their own.
    [Fact]
    public async Task a_salesperson_sees_every_lead_of_their_own_and_a_manager_sees_the_team()
    {
        var karimsFirst = await AddLeadOwnedByAsync(_karim);
        var karimsSecond = await AddLeadOwnedByAsync(_karim);
        var salmas = await AddLeadOwnedByAsync(_salma);

        await using var db = NewContext();
        var leads = new LeadRepository(db);
        var page = PageQuery.From(null, null, null);

        var karimSees = await leads.ListVisibleAsync(Caller.Of(_karim), page);
        karimSees.Items.Select(l => l.Id).Should().BeEquivalentTo([karimsFirst.Id, karimsSecond.Id]);

        var managerSees = await leads.ListVisibleAsync(Caller.Of(_manager), page);
        managerSees.Items.Select(l => l.Id).Should().BeEquivalentTo([karimsFirst.Id, karimsSecond.Id]);

        var ownerSees = await leads.ListVisibleAsync(Caller.Of(_owner), page);
        ownerSees.Items.Select(l => l.Id).Should().BeEquivalentTo([karimsFirst.Id, karimsSecond.Id, salmas.Id]);
    }

    // AC4.3 (ruling: ADR 0012, team = the employees whose manager column names the manager)
    [Fact]
    public async Task a_sales_manager_asking_for_a_record_outside_their_team_gets_404()
    {
        var inTeam = await AddLeadOwnedByAsync(_karim);
        var outsideTeam = await AddLeadOwnedByAsync(_salma);

        await using var db = NewContext();
        var leads = new LeadRepository(db);

        var seen = await leads.GetVisibleAsync(inTeam.Id, Caller.Of(_manager));
        seen.Id.Should().Be(inTeam.Id);

        var ask = () => leads.GetVisibleAsync(outsideTeam.Id, Caller.Of(_manager));
        var refusal = (await ask.Should().ThrowAsync<ApiException>()).Which;
        refusal.Status.Should().Be(404);
    }

    // AC4.5 (ruling: ADR 0012, the owner sees every record)
    [Fact]
    public async Task the_owner_sees_a_record_belonging_to_another_person()
    {
        var karimsLead = await AddLeadOwnedByAsync(_karim);

        await using var db = NewContext();
        var seen = await new LeadRepository(db).GetVisibleAsync(karimsLead.Id, Caller.Of(_owner));

        seen.Id.Should().Be(karimsLead.Id);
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
