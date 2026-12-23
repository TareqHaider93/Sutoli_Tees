using FluentAssertions;
using SutoliTees.Domain.Customers;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// Runs against SQL Server through the real migration, for the same reason as the employee
/// round-trip: only SQL Server can tell an <c>nvarchar</c> column from a <c>varchar</c> one.
/// </summary>
public sealed class ACustomerIsStoredAsGivenTests : IAsyncLifetime
{
    public Task InitializeAsync() => SqlServerDatabase.MigrateIfAvailableAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    // AC3.1
    [SqlServerFact]
    public async Task a_stored_customer_is_read_back()
    {
        var stored = Customer.Create("Dhaka Garments Ltd");

        var read = await StoreAndReadBackAsync(stored);

        read.Id.Should().Be(stored.Id);
    }

    // AC3.4, AC9.1
    [SqlServerTheory]
    [InlineData("ঢাকা গার্মেন্টস লিমিটেড")]
    [InlineData("Dhaka Garments Ltd")]
    public async Task a_customer_name_is_read_back_exactly_as_saved(string name)
    {
        var read = await StoreAndReadBackAsync(Customer.Create(name));

        read.Name.Should().Be(name);
    }

    private static async Task<Customer> StoreAndReadBackAsync(Customer customer)
    {
        await using (var writeDb = SqlServerDatabase.NewContext())
        {
            await new CustomerRepository(writeDb).AddAsync(customer);
        }

        await using var readDb = SqlServerDatabase.NewContext();
        var read = await new CustomerRepository(readDb).FindAsync(customer.Id);
        read.Should().NotBeNull();
        return read!;
    }
}
