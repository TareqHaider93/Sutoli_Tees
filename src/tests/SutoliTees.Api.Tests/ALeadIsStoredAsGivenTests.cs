using FluentAssertions;
using SutoliTees.Auth;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Customers;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// Runs against SQL Server through the real migration: only SQL Server can tell an
/// <c>nvarchar</c> column from a <c>varchar</c> one, or a <c>date</c> from a timestamp.
/// </summary>
public sealed class ALeadIsStoredAsGivenTests : IAsyncLifetime
{
    public Task InitializeAsync() => SqlServerDatabase.MigrateIfAvailableAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    // AC5.2
    [SqlServerFact]
    public async Task a_leads_quantity_sizes_colours_and_deadline_read_back_exactly()
    {
        var owner = Employee.Create("Karim", Roles.Salesperson, isSenior: true, login: "karim.sales");
        var customer = Customer.Create("Dhaka Garments Ltd");
        await using (var seedDb = SqlServerDatabase.NewContext())
        {
            await new EmployeeRepository(seedDb).AddAsync(owner);
            await new CustomerRepository(seedDb).AddAsync(customer);
        }

        var stored = Lead.Create(customer.Id, owner.Id, 300, "S ৫০, M ১৫০, L ১০০", "সাদা, কালো", new DateOnly(2027, 1, 14), DateTimeOffset.UnixEpoch);
        await using (var writeDb = SqlServerDatabase.NewContext())
        {
            await new LeadRepository(writeDb).AddAsync(stored);
        }

        await using var readDb = SqlServerDatabase.NewContext();
        var read = await new LeadRepository(readDb).GetVisibleAsync(stored.Id, Caller.Of(owner));

        read.Should().BeEquivalentTo(new
        {
            Quantity = 300,
            Sizes = "S ৫০, M ১৫০, L ১০০",
            Colours = "সাদা, কালো",
            Deadline = new DateOnly(2027, 1, 14),
        });
    }

    // AC5.5 (ruling: GR-067, ADR 0020): leads.next_follow_up_date is a nullable date with no
    // default, so a stored lead reads back with none.
    [SqlServerFact]
    public async Task a_stored_lead_reads_back_with_no_follow_up_date()
    {
        var owner = Employee.Create("Karim", Roles.Salesperson, isSenior: true, login: $"karim-{Guid.NewGuid():N}");
        var customer = Customer.Create("Dhaka Garments Ltd");
        await using (var seedDb = SqlServerDatabase.NewContext())
        {
            await new EmployeeRepository(seedDb).AddAsync(owner);
            await new CustomerRepository(seedDb).AddAsync(customer);
        }

        var stored = Lead.Create(customer.Id, owner.Id, 300, "M, L", "white", new DateOnly(2027, 1, 14), DateTimeOffset.UnixEpoch);
        await using (var writeDb = SqlServerDatabase.NewContext())
        {
            await new LeadRepository(writeDb).AddAsync(stored);
        }

        await using var readDb = SqlServerDatabase.NewContext();
        var read = await new LeadRepository(readDb).GetVisibleAsync(stored.Id, Caller.Of(owner));

        read.NextFollowUpDate.Should().BeNull();
    }
}
