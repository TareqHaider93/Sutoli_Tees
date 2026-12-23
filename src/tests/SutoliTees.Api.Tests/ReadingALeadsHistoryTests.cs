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
/// Stored and read back through the repository on SQLite: the order is by the row's identity and
/// the scope is a WHERE clause, so SQLite hides neither.
/// </summary>
public sealed class ReadingALeadsHistoryTests : IAsyncLifetime
{
    private static readonly DateTimeOffset Monday = new(2027, 1, 4, 5, 0, 0, TimeSpan.Zero);

    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly Employee _karim = Employee.Create("Karim", Roles.Salesperson, isSenior: true, login: "karim");
    private readonly Employee _salma = Employee.Create("Salma", Roles.Salesperson, isSenior: false, login: "salma");
    private readonly Employee _rafiq = Employee.Create("Rafiq", Roles.Salesperson, isSenior: true, login: "rafiq");
    private Guid _leadId;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        await using var db = NewContext();
        await db.Database.EnsureCreatedAsync();

        var employees = new EmployeeRepository(db);
        await employees.AddAsync(_karim);
        await employees.AddAsync(_salma);
        await employees.AddAsync(_rafiq);
        var customer = Customer.Create("Dhaka Garments Ltd");
        await new CustomerRepository(db).AddAsync(customer);

        var lead = Lead.Create(customer.Id, _karim.Id, 300, "M, L, XL", "white, black", new DateOnly(2027, 1, 14), Monday);
        await new LeadRepository(db).AddAsync(lead);
        _leadId = lead.Id;

        await MoveToAsync(_karim, _salma, Monday.AddHours(2));
        await MoveToAsync(_salma, _rafiq, Monday.AddHours(4));
    }

    public Task DisposeAsync() => _connection.DisposeAsync().AsTask();

    // AC8.3
    [Fact]
    public async Task a_leads_history_reads_back_in_the_order_the_changes_happened()
    {
        await using var db = NewContext();

        var history = await new LeadRepository(db).GetHistoryAsync(_leadId, Caller.Of(_rafiq));

        history.Select(h => h.OwnerEmployeeId).Should().Equal(_karim.Id, _salma.Id, _rafiq.Id);
    }

    // Story 008 edge case: a history outside the caller's scope answers 404.
    [Fact]
    public async Task someone_outside_scope_reading_a_leads_history_gets_404()
    {
        await using var db = NewContext();

        var read = () => new LeadRepository(db).GetHistoryAsync(_leadId, Caller.Of(_salma));

        (await read.Should().ThrowAsync<ApiException>()).Which.Status.Should().Be(404);
    }

    private SutoliTeesDbContext NewContext() =>
        new(new DbContextOptionsBuilder<SutoliTeesDbContext>().UseSqlite(_connection).Options);

    private async Task MoveToAsync(Employee currentOwner, Employee newOwner, DateTimeOffset now)
    {
        await using var db = NewContext();
        var leads = new LeadRepository(db);
        var lead = await leads.GetVisibleForUpdateAsync(_leadId, Caller.Of(currentOwner));
        lead.AssignTo(newOwner.Id, now);
        await leads.SaveAsync();
    }
}
