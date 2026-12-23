using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using SutoliTees.Auth;
using SutoliTees.Data;
using SutoliTees.Domain.Employees;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// Runs against SQL Server through the real migration. On SQLite every text column holds Unicode,
/// so a Bangla round-trip would pass even if <c>name</c> were <c>varchar</c>.
/// </summary>
public sealed class AnEmployeeIsStoredAsGivenTests : IAsyncLifetime
{
    public async Task InitializeAsync()
    {
        if (SqlServerApiFactory.IsAvailable)
        {
            await using var db = NewContext();
            await db.Database.MigrateAsync();
        }
    }

    public Task DisposeAsync() => Task.CompletedTask;

    // AC1.1, AC1.2
    [SqlServerFact]
    public async Task a_stored_employee_is_read_back_with_its_role_seniority_and_login()
    {
        var stored = Employee.Create("Karim", Roles.Salesperson, isSenior: true, login: "karim.sales");

        var read = await StoreAndReadBackAsync(stored);

        read.Should().BeEquivalentTo(new { Role = Roles.Salesperson, IsSenior = true, Login = "karim.sales" });
    }

    // AC1.6
    [SqlServerFact]
    public async Task a_bangla_name_is_read_back_unchanged()
    {
        const string banglaName = "রহিম উদ্দিন";

        var read = await StoreAndReadBackAsync(Employee.Create(banglaName, Roles.Operator, isSenior: false, login: "rahim"));

        read.Name.Should().Be(banglaName);
    }

    private static async Task<Employee> StoreAndReadBackAsync(Employee employee)
    {
        await using (var writeDb = NewContext())
        {
            await new EmployeeRepository(writeDb).AddAsync(employee);
        }

        await using var readDb = NewContext();
        var read = await new EmployeeRepository(readDb).FindAsync(employee.Id);
        read.Should().NotBeNull();
        return read!;
    }

    private static SutoliTeesDbContext NewContext() =>
        new(new DbContextOptionsBuilder<SutoliTeesDbContext>()
            .UseSqlServer(Environment.GetEnvironmentVariable("ConnectionStrings__Sutoli"))
            .Options);
}
