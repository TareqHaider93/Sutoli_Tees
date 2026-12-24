using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Data.Seed;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Employees;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// <c>GET /roster?week=</c> and <c>POST /roster-entries</c> through the real application on
/// SQLite. Each test uses its own employees and its own week, so the shared in-memory database
/// never mixes two tests' rows.
/// </summary>
public sealed class RosterWeekAndRefusalsTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    // AC13.2
    [Fact]
    public async Task the_roster_for_a_week_lists_who_works_which_day_and_shift()
    {
        await SeedShiftsAsync();
        var owner = await SeedEmployeeAsync("Tareq", Roles.Owner);
        var first = await SeedEmployeeAsync("Karim", Roles.Salesperson);
        var second = await SeedEmployeeAsync("Salma", Roles.Salesperson);

        (await AddEntryAsync(first.Id.ToString(), "2027-01-04", Seeder.FirstShiftId.ToString(), owner))
            .StatusCode.Should().Be(HttpStatusCode.Created);
        (await AddEntryAsync(first.Id.ToString(), "2027-01-05", Seeder.SecondShiftId.ToString(), owner))
            .StatusCode.Should().Be(HttpStatusCode.Created);
        (await AddEntryAsync(second.Id.ToString(), "2027-01-05", Seeder.FirstShiftId.ToString(), owner))
            .StatusCode.Should().Be(HttpStatusCode.Created);

        var response = await ReadWeekAsync("2027-01-04", owner);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var week = (await response.Content.ReadFromJsonAsync<RosterWeekResponse>())!;

        // ADR 0025: the whole Monday–Sunday week, every day present in order, not paged.
        week.Days.Should().HaveCount(7);
        week.Days.Select(d => d.Date).Should().Equal(
            Enumerable.Range(0, 7).Select(offset => new DateOnly(2027, 1, 4).AddDays(offset)));

        var entries = week.Days
            .SelectMany(d => d.Entries.Select(e => new { Date = d.Date, e.EmployeeId, e.EmployeeName, e.ShiftId }))
            .ToList();
        entries.Should().HaveCount(3);
        entries.Select(e => new { e.Date, e.EmployeeId, e.ShiftId }).Should().BeEquivalentTo(new[]
        {
            new { Date = new DateOnly(2027, 1, 4), EmployeeId = first.Id, ShiftId = Seeder.FirstShiftId },
            new { Date = new DateOnly(2027, 1, 5), EmployeeId = first.Id, ShiftId = Seeder.SecondShiftId },
            new { Date = new DateOnly(2027, 1, 5), EmployeeId = second.Id, ShiftId = Seeder.FirstShiftId },
        });
        entries.Should().Contain(e => e.EmployeeId == first.Id && e.EmployeeName == "Karim");

        // The two shifts carry their Dhaka wall-clock times.
        week.Shifts.Select(s => new { s.Id, s.StartsAt, s.EndsAt }).Should().BeEquivalentTo(new[]
        {
            new { Id = Seeder.FirstShiftId, StartsAt = "10:00", EndsAt = "16:00" },
            new { Id = Seeder.SecondShiftId, StartsAt = "16:00", EndsAt = "22:00" },
        });
    }

    // AC13.2 (ADR 0016 GR-030)
    [Fact]
    public async Task a_non_monday_week_answers_not_a_monday()
    {
        var owner = await SeedEmployeeAsync("Tareq", Roles.Owner);

        var response = await ReadWeekAsync("2027-01-05", owner);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var error = (await response.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Errors
            .Should().ContainSingle().Which;
        error.Field.Should().Be("week");
        error.Code.Should().Be("not_a_monday");
    }

    // AC13.3, AC13.4, AC13.5, AC14.1, AC14.2, AC14.3, AC14.4 (ADR 0018 GR-045, GR-052)
    [Fact]
    public async Task the_roster_refuses_approved_leave_and_a_second_entry_naming_the_field()
    {
        await SeedShiftsAsync();
        var owner = await SeedEmployeeAsync("Tareq", Roles.Owner);
        var onLeave = await SeedEmployeeAsync("Karim", Roles.Salesperson);
        var pending = await SeedEmployeeAsync("Salma", Roles.Salesperson);

        // An approved leave request covering 2027-01-19 (Tuesday, a working day).
        var leave = await RequestLeaveAsync(onLeave, "2027-01-19", "2027-01-19");
        leave.StatusCode.Should().Be(HttpStatusCode.Created);
        var leaveId = (await leave.Content.ReadFromJsonAsync<LeaveRequestResponse>())!.Id;
        var approve = new HttpRequestMessage(HttpMethod.Post, $"/leave-requests/{leaveId}/approve");
        approve.Headers.Add("Cookie", await LoginCookieAsync(owner));
        (await _client.SendAsync(approve)).StatusCode.Should().Be(HttpStatusCode.OK);

        // AC13.3, AC13.5: refused naming employeeId with on_approved_leave; nothing stored.
        var refused = await AddEntryAsync(onLeave.Id.ToString(), "2027-01-19", Seeder.FirstShiftId.ToString(), owner);
        refused.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var refusedError = (await refused.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Errors
            .Should().ContainSingle().Which;
        refusedError.Field.Should().Be("employeeId");
        refusedError.Code.Should().Be("on_approved_leave");
        (await CountEntriesAsync(onLeave.Id)).Should().Be(0);

        // AC13.4: a pending leave request does not refuse the entry.
        var pendingLeave = await RequestLeaveAsync(pending, "2027-01-20", "2027-01-20");
        pendingLeave.StatusCode.Should().Be(HttpStatusCode.Created);

        var first = await AddEntryAsync(pending.Id.ToString(), "2027-01-20", Seeder.FirstShiftId.ToString(), owner);
        first.StatusCode.Should().Be(HttpStatusCode.Created);
        var stored = (await first.Content.ReadFromJsonAsync<RosterEntryResponse>())!;
        stored.EmployeeId.Should().Be(pending.Id);
        stored.EmployeeName.Should().Be("Salma");
        stored.ShiftId.Should().Be(Seeder.FirstShiftId);

        // AC14.1, AC14.4: a second shift on the same day is refused, naming employeeId.
        var conflict = await AddEntryAsync(pending.Id.ToString(), "2027-01-20", Seeder.SecondShiftId.ToString(), owner);
        conflict.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var conflictError = (await conflict.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Errors
            .Should().ContainSingle().Which;
        conflictError.Field.Should().Be("employeeId");
        conflictError.Code.Should().Be("already_rostered_that_day");

        // AC14.2, AC13.5: the existing entry is unchanged and no second entry is stored.
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
            var day = new DateOnly(2027, 1, 20);
            var rows = await db.RosterEntries.AsNoTracking()
                .Where(r => r.EmployeeId == pending.Id && r.Day == day)
                .ToListAsync();
            rows.Should().ContainSingle().Which.ShiftId.Should().Be(Seeder.FirstShiftId);
        }

        // A resubmission of the identical entry is a duplicate — 409 (ADR 0018 GR-052).
        var duplicate = await AddEntryAsync(pending.Id.ToString(), "2027-01-20", Seeder.FirstShiftId.ToString(), owner);
        duplicate.StatusCode.Should().Be(HttpStatusCode.Conflict);

        // AC14.3: the same person on a different day is accepted.
        var otherDay = await AddEntryAsync(pending.Id.ToString(), "2027-01-21", Seeder.FirstShiftId.ToString(), owner);
        otherDay.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    // AC13.6
    [Fact]
    public async Task a_salesperson_reads_only_their_own_roster_entries()
    {
        await SeedShiftsAsync();
        var owner = await SeedEmployeeAsync("Tareq", Roles.Owner);
        var karim = await SeedEmployeeAsync("Karim", Roles.Salesperson);
        var salma = await SeedEmployeeAsync("Salma", Roles.Salesperson);

        (await AddEntryAsync(karim.Id.ToString(), "2027-01-11", Seeder.FirstShiftId.ToString(), owner))
            .StatusCode.Should().Be(HttpStatusCode.Created);
        (await AddEntryAsync(salma.Id.ToString(), "2027-01-11", Seeder.FirstShiftId.ToString(), owner))
            .StatusCode.Should().Be(HttpStatusCode.Created);

        var response = await ReadWeekAsync("2027-01-11", karim);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var week = (await response.Content.ReadFromJsonAsync<RosterWeekResponse>())!;
        var entries = week.Days.SelectMany(d => d.Entries).ToList();
        entries.Should().ContainSingle().Which.EmployeeId.Should().Be(karim.Id);
    }

    // ADR 0013 — a salesperson may not add a roster entry → 403.
    [Fact]
    public async Task a_salesperson_may_not_add_a_roster_entry()
    {
        await SeedShiftsAsync();
        var karim = await SeedEmployeeAsync("Karim", Roles.Salesperson);

        var response = await AddEntryAsync(karim.Id.ToString(), "2027-01-25", Seeder.FirstShiftId.ToString(), karim);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private async Task<HttpResponseMessage> RequestLeaveAsync(Employee caller, string start, string end)
    {
        // ADR 0023: a signed-in caller logs in through POST /auth/login and carries the cookie —
        // the X-Employee-Id header is retired.
        var request = new HttpRequestMessage(HttpMethod.Post, "/leave-requests")
        {
            Content = JsonContent.Create(new CreateLeaveRequest(start, end)),
        };
        request.Headers.Add("Cookie", await LoginCookieAsync(caller));
        return await _client.SendAsync(request);
    }

    private async Task<HttpResponseMessage> AddEntryAsync(string employeeId, string day, string shiftId, Employee caller)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/roster-entries")
        {
            Content = JsonContent.Create(new CreateRosterEntry(employeeId, day, shiftId)),
        };
        request.Headers.Add("Cookie", await LoginCookieAsync(caller));
        return await _client.SendAsync(request);
    }

    private async Task<HttpResponseMessage> ReadWeekAsync(string week, Employee caller)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/roster?week={week}");
        request.Headers.Add("Cookie", await LoginCookieAsync(caller));
        return await _client.SendAsync(request);
    }

    private async Task<string> LoginCookieAsync(Employee employee)
    {
        var response = await _client.PostAsJsonAsync(
            "/auth/login", new LoginRequest(employee.Login, Password));
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return response.Headers.GetValues("Set-Cookie").Single().Split(';')[0];
    }

    private const string Password = "Sutoli-Tees1!";

    private async Task SeedShiftsAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<Seeder>().SeedAsync();
    }

    private async Task<Employee> SeedEmployeeAsync(string name, string role)
    {
        var email = $"{name.ToLowerInvariant()}-{Guid.NewGuid():N}@sutolitees.test";
        var employee = Employee.Create(name, role, isSenior: false, login: email);
        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<EmployeeRepository>().AddAsync(employee);

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser { UserName = email, Email = email, EmployeeId = employee.Id };
        var created = await users.CreateAsync(user, Password);
        created.Succeeded.Should().BeTrue();
        return employee;
    }

    private async Task<int> CountEntriesAsync(Guid employeeId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        return await db.RosterEntries.AsNoTracking().CountAsync(r => r.EmployeeId == employeeId);
    }
}
