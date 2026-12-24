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
using SutoliTees.Domain.Attendance;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Roster;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// <c>POST /attendance/check-in</c> and <c>POST /attendance/check-out</c> through the real
/// application on SQLite, with the clock pinned mid-shift on the seeded first shift's date
/// (2026-01-01, 05:00 UTC = 11:00 Dhaka). The checked-in state literal is waiting on a ruling and
/// is never asserted; <c>out</c> is ruled (ADR 0016 GR-033).
/// </summary>
public sealed class CheckingInAndOutTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private static readonly DateTimeOffset MidShift = new(2026, 1, 1, 5, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly ShiftDay = new(2026, 1, 1);

    private readonly HttpClient _client = factory.CreateClient();

    // AC12.1, AC12.2
    [Fact]
    public async Task an_employee_checks_in_and_checks_out_on_the_same_record()
    {
        var employee = await SeedRosteredEmployeeAsync(Seeder.FirstShiftId);
        factory.Clock.Set(MidShift);

        var checkedIn = await PostAsync("/attendance/check-in", employee);
        checkedIn.StatusCode.Should().Be(HttpStatusCode.Created);
        var opened = (await checkedIn.Content.ReadFromJsonAsync<AttendanceResponse>())!;
        opened.EmployeeId.Should().Be(employee.Id);
        opened.CheckedInAt.Should().Be(MidShift);
        opened.CheckedOutAt.Should().BeNull();

        var checkOutAt = MidShift.AddHours(1);
        factory.Clock.Set(checkOutAt);
        var checkedOut = await PostAsync("/attendance/check-out", employee);

        checkedOut.StatusCode.Should().Be(HttpStatusCode.OK);
        var closed = (await checkedOut.Content.ReadFromJsonAsync<AttendanceResponse>())!;
        closed.Id.Should().Be(opened.Id);
        closed.CheckedInAt.Should().Be(MidShift);
        closed.CheckedOutAt.Should().Be(checkOutAt);
        closed.State.Should().Be(AttendanceStates.Out);
    }

    // AC12.5 (ADR 0018 GR-052)
    [Fact]
    public async Task a_second_check_in_answers_409_and_stores_no_second_record()
    {
        var employee = await SeedRosteredEmployeeAsync(Seeder.FirstShiftId);
        factory.Clock.Set(MidShift);

        (await PostAsync("/attendance/check-in", employee)).StatusCode.Should().Be(HttpStatusCode.Created);
        var second = await PostAsync("/attendance/check-in", employee);

        second.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await CountAttendanceAsync(employee.Id)).Should().Be(1);
    }

    // AC12.7 (ADR 0018 GR-034) — no roster entry, or a roster entry for a shift that is not
    // running now, both answer 422 naming employeeId with code not_rostered_now.
    [Fact]
    public async Task a_check_in_without_a_roster_entry_for_a_running_shift_answers_not_rostered_now()
    {
        factory.Clock.Set(MidShift);
        var notRostered = await SeedRosteredEmployeeAsync(shiftId: null);
        var otherShift = await SeedRosteredEmployeeAsync(Seeder.SecondShiftId);

        foreach (var employee in new[] { notRostered, otherShift })
        {
            var response = await PostAsync("/attendance/check-in", employee);

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
            var error = (await response.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Errors
                .Should().ContainSingle().Which;
            error.Field.Should().Be("employeeId");
            error.Code.Should().Be("not_rostered_now");
            (await CountAttendanceAsync(employee.Id)).Should().Be(0);
        }
    }

    private async Task<HttpResponseMessage> PostAsync(string path, Employee caller)
    {
        // ADR 0023: a signed-in caller logs in through POST /auth/login and carries the cookie —
        // the X-Employee-Id header is retired.
        var request = new HttpRequestMessage(HttpMethod.Post, path);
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

    private async Task<Employee> SeedRosteredEmployeeAsync(Guid? shiftId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();

        // The demo seed checks in every salesperson it finds, so it runs once, before this test's
        // own employees exist. A later run would open an attendance record for an employee a test
        // is about to check in, and the ruled 409 for a second check-in would answer first.
        if (!await db.Employees.AnyAsync(e => e.Login == Seeder.OwnerEmail))
        {
            await scope.ServiceProvider.GetRequiredService<Seeder>().SeedAsync();
        }

        var email = $"{Guid.NewGuid():N}@sutolitees.test";
        var employee = Employee.Create("Karim", Roles.Salesperson, isSenior: true, login: email);
        await new EmployeeRepository(db).AddAsync(employee);

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser { UserName = email, Email = email, EmployeeId = employee.Id };
        var created = await users.CreateAsync(user, Password);
        created.Succeeded.Should().BeTrue();

        if (shiftId is not null)
        {
            await new RosterEntryRepository(db).AddAsync(
                RosterEntry.Create(employee.Id, ShiftDay, shiftId.Value));
        }

        return employee;
    }

    private const string Password = "Sutoli-Tees1!";

    private async Task<int> CountAttendanceAsync(Guid employeeId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        return await db.Attendance.AsNoTracking().CountAsync(a => a.EmployeeId == employeeId);
    }
}
