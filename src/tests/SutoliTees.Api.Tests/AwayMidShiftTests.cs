using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Data;
using SutoliTees.Data.Seed;
using SutoliTees.Domain.Attendance;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leave;
using SutoliTees.Domain.Roster;
using SutoliTees.Domain.Shifts;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// The single "at work" rule read through the repository on SQLite: away is not checked in, or
/// checked in then checked out, even mid-shift (AC12.3, AC12.4; MR-5). The instant is mid-shift on
/// the seeded first shift's date (2026-01-01, 05:00 UTC = 11:00 Dhaka); the 16:00 boundary is
/// waiting on a ruling and is never used.
/// </summary>
public sealed class AwayMidShiftTests : IAsyncLifetime
{
    private static readonly DateTimeOffset MidShift = new(2026, 1, 1, 5, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly ShiftDay = new(2026, 1, 1);

    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private Employee _karim = null!;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        await using var db = NewContext();
        await db.Database.EnsureCreatedAsync();

        _karim = Employee.Create("Karim", Roles.Salesperson, isSenior: true, login: "karim");
        await new EmployeeRepository(db).AddAsync(_karim);

        db.Shifts.Add(Shift.Define(
            Seeder.FirstShiftId,
            "10:00-16:00",
            new DateTimeOffset(2026, 1, 1, 4, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.Zero)));
        await db.SaveChangesAsync();

        await new RosterEntryRepository(db).AddAsync(
            RosterEntry.Create(_karim.Id, ShiftDay, Seeder.FirstShiftId));
    }

    public Task DisposeAsync() => _connection.DisposeAsync().AsTask();

    // AC12.3, AC12.4
    [Fact]
    public async Task a_checked_out_or_not_checked_in_person_is_away_mid_shift()
    {
        (await IsAtWorkAsync()).Should().BeFalse();

        await using (var db = NewContext())
        {
            await new AttendanceRepository(db).AddAsync(Attendance.CheckIn(_karim.Id, MidShift.AddMinutes(-30)));
        }

        (await IsAtWorkAsync()).Should().BeTrue();

        await using (var db = NewContext())
        {
            var attendance = new AttendanceRepository(db);
            var open = (await attendance.FindOpenAsync(_karim.Id))!;
            open.CheckOut(MidShift.AddMinutes(-5));
            await attendance.SaveAsync();
        }

        // The shift is still running at MidShift, yet the person counts as away (AC12.3).
        (await IsAtWorkAsync()).Should().BeFalse();
    }

    // ADR 0016 GR-033 — the repository write the per-minute job calls (the job itself is bolt
    // 004's LeadDeadlineJob): a missed check-out is closed once, and a repeated run does nothing.
    [Fact]
    public async Task closing_a_missed_check_out_at_shift_end_is_idempotent()
    {
        await using (var db = NewContext())
        {
            var attendance = new AttendanceRepository(db);
            var record = Attendance.CheckIn(_karim.Id, MidShift.AddMinutes(-30));
            await attendance.AddAsync(record);

            await attendance.CloseAtShiftEndAsync(record);
            await attendance.CloseAtShiftEndAsync(record);
        }

        await using var readDb = NewContext();
        var stored = await readDb.Attendance.AsNoTracking().SingleAsync(a => a.EmployeeId == _karim.Id);
        stored.State.Should().Be(AttendanceStates.Out);
    }

    private async Task<bool> IsAtWorkAsync()
    {
        await using var db = NewContext();
        var rule = new AtWorkRule(
            new RosterEntryRepository(db),
            new AttendanceRepository(db),
            new LeaveRequestRepository(db),
            new CompanyTimeZone(CompanyTimeZone.DefaultId));
        return await rule.IsAtWorkAsync(_karim.Id, MidShift);
    }

    private SutoliTeesDbContext NewContext() =>
        new(new DbContextOptionsBuilder<SutoliTeesDbContext>().UseSqlite(_connection).Options);
}
