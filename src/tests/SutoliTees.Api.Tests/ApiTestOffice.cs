using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Auth;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Data.Seed;
using SutoliTees.Domain.Attendance;
using SutoliTees.Domain.Customers;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leave;
using SutoliTees.Domain.Leads;
using SutoliTees.Domain.Roster;
using SutoliTees.Domain.Shifts;

namespace SutoliTees.Api.Tests;

/// <summary>
/// The shared set-up the bolt 004 and 005 API tests need: the two shifts, signed-in employees,
/// roster, leave and attendance rows, and stored leads. It writes straight to the context instead
/// of <see cref="Seeder.SeedAsync"/>, so a class database holds only what its tests put there.
/// </summary>
internal static class ApiTestOffice
{
    public const string Password = "Sutoli-Tees1!";

    public static HttpClient Client(SqliteApiFactory factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });

    public static async Task SeedShiftsAsync(SqliteApiFactory factory)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        if (await db.Shifts.AnyAsync())
        {
            return;
        }

        db.Shifts.Add(Shift.Define(
            Seeder.FirstShiftId,
            "10:00-16:00",
            new DateTimeOffset(2026, 1, 1, 4, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.Zero)));
        db.Shifts.Add(Shift.Define(
            Seeder.SecondShiftId,
            "16:00-22:00",
            new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 1, 1, 16, 0, 0, TimeSpan.Zero)));
        await db.SaveChangesAsync();
    }

    public static async Task<Employee> SeedEmployeeAsync(
        SqliteApiFactory factory,
        string name,
        string role,
        bool isSenior = false,
        Guid? managerEmployeeId = null)
    {
        var email = $"{name.ToLowerInvariant()}-{Guid.NewGuid():N}@sutolitees.test";
        var employee = Employee.Create(name, role, isSenior, email, managerEmployeeId);
        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<EmployeeRepository>().AddAsync(employee);

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser { UserName = email, Email = email, EmployeeId = employee.Id };
        var created = await users.CreateAsync(user, Password);
        created.Succeeded.Should().BeTrue();
        return employee;
    }

    public static async Task<string> LoginCookieAsync(HttpClient client, Employee employee)
    {
        var response = await client.PostAsJsonAsync("/auth/login", new LoginRequest(employee.Login, Password));
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return response.Headers.GetValues("Set-Cookie").Single().Split(';')[0];
    }

    public static async Task<HttpResponseMessage> SendAsync(
        HttpClient client, HttpMethod method, string path, Employee? caller, object? body = null)
    {
        var request = new HttpRequestMessage(method, path);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        if (caller is not null)
        {
            request.Headers.Add("Cookie", await LoginCookieAsync(client, caller));
        }

        return await client.SendAsync(request);
    }

    public static Task<HttpResponseMessage> GetAsync(HttpClient client, string path, Employee? caller) =>
        SendAsync(client, HttpMethod.Get, path, caller);

    public static Task<HttpResponseMessage> PostAsync(HttpClient client, string path, Employee caller, object? body = null) =>
        SendAsync(client, HttpMethod.Post, path, caller, body);

    public static async Task RosterAsync(SqliteApiFactory factory, Guid employeeId, DateOnly day, Guid? shiftId = null)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        await new RosterEntryRepository(db).AddAsync(RosterEntry.Create(employeeId, day, shiftId ?? Seeder.FirstShiftId));
    }

    public static async Task CheckInAsync(SqliteApiFactory factory, Guid employeeId, DateTimeOffset at)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        await new AttendanceRepository(db).AddAsync(Attendance.CheckIn(employeeId, at));
    }

    public static async Task CheckOutAsync(SqliteApiFactory factory, Guid employeeId, DateTimeOffset at)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        var attendance = new AttendanceRepository(db);
        var record = await attendance.FindOpenAsync(employeeId);
        record.Should().NotBeNull();
        record!.CheckOut(at);
        await attendance.SaveAsync();
    }

    public static async Task PlaceAtWorkAsync(
        SqliteApiFactory factory, Guid employeeId, DateOnly day, DateTimeOffset at, Guid? shiftId = null)
    {
        await RosterAsync(factory, employeeId, day, shiftId);
        await CheckInAsync(factory, employeeId, at);
    }

    public static async Task<LeaveRequest> SeedLeaveAsync(
        SqliteApiFactory factory, Guid employeeId, DateOnly start, DateOnly end, bool approve)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        var leave = LeaveRequest.Create(employeeId, start, end);
        if (approve)
        {
            leave.Approve();
        }

        await new LeaveRequestRepository(db).AddAsync(leave);
        return leave;
    }

    public static async Task SetLeaveStatusAsync(SqliteApiFactory factory, Guid leaveId, string status)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE leave_requests SET status = {status} WHERE id = {leaveId}");
    }

    public static async Task<Guid> SeedLeadAsync(
        SqliteApiFactory factory,
        string customerName,
        Guid? ownerEmployeeId,
        int quantity,
        DateOnly deadline,
        DateTimeOffset now)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        var customer = Customer.Create(customerName);
        await new CustomerRepository(db).AddAsync(customer);
        var lead = Lead.Create(customer.Id, ownerEmployeeId, quantity, "M, L", "white", deadline, now, customerName);
        await new LeadRepository(db).AddAsync(lead);
        return lead.Id;
    }

    /// <summary>Walks the lead forward one legal step at a time to the stage asked for, all at <paramref name="at"/>.</summary>
    public static async Task WalkLeadToAsync(
        SqliteApiFactory factory,
        Guid leadId,
        string target,
        DateTimeOffset at,
        decimal? amount = null,
        string? reason = null)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        var lead = await db.Leads.SingleAsync(l => l.Id == leadId);
        if (target == Stages.Lost)
        {
            lead.MoveTo(Stages.Lost, reason ?? "No longer buying", null, at);
        }
        else
        {
            if (lead.Stage == Stages.New && (target == Stages.Quotation || target == Stages.Won))
            {
                lead.MoveTo(Stages.Contacted, null, null, at);
            }

            if (lead.Stage == Stages.Contacted && target == Stages.Won)
            {
                lead.MoveTo(Stages.Quotation, null, null, at);
            }

            lead.MoveTo(target, null, target == Stages.Won ? amount : null, at);
        }

        await db.SaveChangesAsync();
    }

    /// <summary>Gives an unowned lead an owner at the given instant, writing the history row.</summary>
    public static async Task AssignLeadAsync(SqliteApiFactory factory, Guid leadId, Guid ownerEmployeeId, DateTimeOffset at)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        var lead = await db.Leads.SingleAsync(l => l.Id == leadId);
        lead.AssignTo(ownerEmployeeId, at);
        await db.SaveChangesAsync();
    }

    public static async Task<Lead?> FindLeadAsync(SqliteApiFactory factory, Guid leadId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        return await db.Leads.AsNoTracking().SingleOrDefaultAsync(l => l.Id == leadId);
    }
}
