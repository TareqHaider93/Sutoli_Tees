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
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Customers;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;
using SutoliTees.Domain.Leave;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// <c>POST /leave-requests</c> and <c>POST /leave-requests/{id}/approve</c> through the real
/// application on SQLite. The scope rule is a WHERE clause, so SQLite hides nothing here.
/// </summary>
public sealed class RequestingAndApprovingLeaveTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    // AC10.1, AC10.2
    [Fact]
    public async Task an_employee_requests_leave_and_an_approver_approves_it()
    {
        var employee = await SeedEmployeeAsync("Salma", Roles.Salesperson);
        var owner = await SeedEmployeeAsync("Tareq", Roles.Owner);

        var created = await RequestLeaveAsync(employee, "2026-12-31", "2026-12-31");

        created.StatusCode.Should().Be(HttpStatusCode.Created);
        var stored = (await created.Content.ReadFromJsonAsync<LeaveRequestResponse>())!;
        stored.Status.Should().Be(LeaveStatus.Pending);
        stored.WorkingDays.Should().Be(1);

        var approved = await ApproveAsync(stored.Id, owner);

        approved.StatusCode.Should().Be(HttpStatusCode.OK);
        (await approved.Content.ReadFromJsonAsync<LeaveRequestResponse>())!.Status.Should().Be(LeaveStatus.Approved);
    }

    // AC10.6 — a leave request outside the approver's scope answers 404, the same answer as a
    // request that does not exist (ADR 0003, ADR 0018 GR-015).
    [Fact]
    public async Task a_leave_request_outside_scope_answers_404()
    {
        var employee = await SeedEmployeeAsync("Salma", Roles.Salesperson);
        var manager = await SeedEmployeeAsync("Rina", Roles.SalesManager);
        var request = await SeedLeaveRequestAsync(employee, new DateOnly(2026, 12, 31), new DateOnly(2026, 12, 31));

        var notYours = await ApproveAsync(request.Id, manager);
        var missing = await ApproveAsync(Guid.NewGuid(), manager);

        notYours.StatusCode.Should().Be(HttpStatusCode.NotFound);
        notYours.StatusCode.Should().Be(missing.StatusCode);
        (await notYours.Content.ReadAsStringAsync()).Should().Be(await missing.Content.ReadAsStringAsync());
    }

    // AC11.7 — approving leave touches the leave request alone and moves no lead (ADR 0017 GR-040).
    [Fact]
    public async Task approving_leave_moves_none_of_that_persons_open_leads()
    {
        var employee = await SeedEmployeeAsync("Karim", Roles.Salesperson);
        var owner = await SeedEmployeeAsync("Tareq", Roles.Owner);
        var lead = await SeedLeadOwnedByAsync(employee);
        var request = await SeedLeaveRequestAsync(employee, new DateOnly(2026, 12, 31), new DateOnly(2026, 12, 31));

        var approved = await ApproveAsync(request.Id, owner);
        approved.StatusCode.Should().Be(HttpStatusCode.OK);

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        var read = await new LeadRepository(db).GetVisibleAsync(lead.Id, Caller.Of(owner));
        read.OwnerEmployeeId.Should().Be(employee.Id);
        read.Should().BeEquivalentTo(new { Stage = Stages.New });
    }

    // ADR 0013 / ADR 0018 — a salesperson may not call approve at all → 403.
    [Fact]
    public async Task a_salesperson_may_not_approve_leave()
    {
        var employee = await SeedEmployeeAsync("Salma", Roles.Salesperson);
        var someoneElse = await SeedEmployeeAsync("Karim", Roles.Salesperson);
        var request = await SeedLeaveRequestAsync(employee, new DateOnly(2026, 12, 31), new DateOnly(2026, 12, 31));

        var response = await ApproveAsync(request.Id, someoneElse);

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

    private async Task<HttpResponseMessage> ApproveAsync(Guid leaveRequestId, Employee caller)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"/leave-requests/{leaveRequestId}/approve");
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

    private async Task<LeaveRequest> SeedLeaveRequestAsync(Employee employee, DateOnly start, DateOnly end)
    {
        var request = LeaveRequest.Create(employee.Id, start, end);
        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<LeaveRequestRepository>().AddAsync(request);
        return request;
    }

    private async Task<Lead> SeedLeadOwnedByAsync(Employee owner)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        var customer = Customer.Create("Dhaka Garments Ltd");
        await new CustomerRepository(db).AddAsync(customer);
        var lead = Lead.Create(customer.Id, owner.Id, 300, "M, L", "white", new DateOnly(2027, 1, 14), DateTimeOffset.UnixEpoch);
        await new LeadRepository(db).AddAsync(lead);
        return lead;
    }
}
