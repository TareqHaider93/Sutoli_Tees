using FluentAssertions;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Customers;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// SQL Server only: SQLite compares text by code point, so it would hide both a varchar column
/// and a collation that gives Bengali characters no weight and lets a Bangla search match every
/// name. Each test searches as its own new salesperson, so customers left by other tests are out
/// of scope.
/// </summary>
public sealed class ANameInBanglaSavesAndSearchesTests : IAsyncLifetime
{
    private static readonly DateOnly Deadline = new(2027, 1, 14);

    public Task InitializeAsync() => SqlServerDatabase.MigrateIfAvailableAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    // AC9.2
    [SqlServerFact]
    public async Task a_bangla_lost_reason_is_read_back_unchanged()
    {
        const string reason = "অন্য প্রিন্টার কম দামে দিয়েছে";
        var (owner, customers) = await SeedAsync("Dhaka Garments Ltd");
        var lead = Lead.Create(customers[0].Id, owner.Id, 300, "M, L", "white", Deadline, DateTimeOffset.UnixEpoch);
        lead.MoveTo(Stages.Lost, reason, null, DateTimeOffset.UnixEpoch);
        await using (var writeDb = SqlServerDatabase.NewContext())
        {
            await new LeadRepository(writeDb).AddAsync(lead);
        }

        await using var readDb = SqlServerDatabase.NewContext();
        var read = await new LeadRepository(readDb).GetVisibleAsync(lead.Id, Caller.Of(owner));

        read.LostReason.Should().Be(reason);
    }

    // AC9.3
    [SqlServerFact]
    public async Task part_of_a_bangla_name_finds_the_customer_and_no_other()
    {
        var (owner, _) = await SeedAsync("ঢাকা গার্মেন্টস লিমিটেড", "চট্টগ্রাম প্রিন্টস");

        var found = await SearchAsync("গার্মেন্টস", owner);

        found.Should().Equal("ঢাকা গার্মেন্টস লিমিটেড");
    }

    // AC9.4
    [SqlServerFact]
    public async Task part_of_an_english_name_finds_the_customer_whatever_the_case()
    {
        var (owner, _) = await SeedAsync("Dhaka Garments Ltd", "Chittagong Prints");

        var found = await SearchAsync("garments", owner);

        found.Should().Equal("Dhaka Garments Ltd");
    }

    private static async Task<IEnumerable<string>> SearchAsync(string text, Employee caller)
    {
        await using var db = SqlServerDatabase.NewContext();
        var page = await new CustomerRepository(db).SearchAsync(text, Caller.Of(caller), PageQuery.From(null, null, null));
        return page.Items.Select(c => c.Name);
    }

    // A salesperson owning one lead for each named customer.
    private static async Task<(Employee Owner, List<Customer> Customers)> SeedAsync(params string[] names)
    {
        await using var db = SqlServerDatabase.NewContext();
        var owner = Employee.Create("Karim", Roles.Salesperson, isSenior: true, login: $"karim-{Guid.NewGuid():N}");
        await new EmployeeRepository(db).AddAsync(owner);

        var customers = new List<Customer>();
        foreach (var name in names)
        {
            var customer = Customer.Create(name);
            await new CustomerRepository(db).AddAsync(customer);
            await new LeadRepository(db).AddAsync(
                Lead.Create(customer.Id, owner.Id, 300, "M, L", "white", Deadline, DateTimeOffset.UnixEpoch));
            customers.Add(customer);
        }

        return (owner, customers);
    }
}
