using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SutoliTees.Auth;
using SutoliTees.Data;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leave;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// The absence rule read through the repository on SQLite: only approved leave makes a person
/// absent (MR-5; AC10.3, AC10.5, AC11.3–AC11.6). The status is written straight into the row
/// because no route sets refused or cancelled (ADR 0018).
/// </summary>
public sealed class OnlyApprovedLeaveMakesAPersonAbsentTests : IAsyncLifetime
{
    private static readonly DateOnly CoveredDay = new(2027, 1, 4); // Monday, a working day

    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private Employee _employee = null!;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        await using var db = NewContext();
        await db.Database.EnsureCreatedAsync();

        _employee = Employee.Create("Salma", Roles.Salesperson, isSenior: false, login: "salma");
        await new EmployeeRepository(db).AddAsync(_employee);
    }

    public Task DisposeAsync() => _connection.DisposeAsync().AsTask();

    // AC10.3, AC10.5, AC11.3, AC11.4, AC11.5, AC11.6 — the four statuses are one set: only
    // approved makes a person absent; pending, refused and cancelled leave them present.
    [Theory]
    [InlineData(LeaveStatus.Pending)]
    [InlineData(LeaveStatus.Approved)]
    [InlineData(LeaveStatus.Refused)]
    [InlineData(LeaveStatus.Cancelled)]
    public async Task only_approved_leave_makes_a_person_absent(string status)
    {
        var request = LeaveRequest.Create(_employee.Id, CoveredDay, CoveredDay.AddDays(1));
        await using (var writeDb = NewContext())
        {
            await new LeaveRequestRepository(writeDb).AddAsync(request);
            writeDb.Entry(request).Property(r => r.Status).CurrentValue = status;
            await writeDb.SaveChangesAsync();
        }

        await using var db = NewContext();
        var leave = new LeaveRequestRepository(db);

        (await leave.HasApprovedLeaveCoveringAsync(_employee.Id, CoveredDay))
            .Should().Be(status == LeaveStatus.Approved);
        (await leave.HasApprovedLeaveCoveringAsync(_employee.Id, CoveredDay.AddDays(-1)))
            .Should().BeFalse();
    }

    private SutoliTeesDbContext NewContext() =>
        new(new DbContextOptionsBuilder<SutoliTeesDbContext>().UseSqlite(_connection).Options);
}
