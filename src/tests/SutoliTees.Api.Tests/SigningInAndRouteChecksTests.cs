using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Data.Seed;
using SutoliTees.Domain.Customers;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;
using SutoliTees.Domain.Roster;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// Story 002 (AC2.1–AC2.6): sign-in through <c>POST /auth/login</c>, the cookie, and the route
/// checks of ADR 0013, ADR 0014, ADR 0018 and ADR 0023 through the real application on SQLite.
/// The client stores no cookies, so every request carries exactly the cookie the test gives it.
/// </summary>
public sealed class SigningInAndRouteChecksTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private static readonly JsonSerializerOptions WebJson = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _client = factory.CreateClient(
        new WebApplicationFactoryClientOptions { HandleCookies = false });

    // AC2.1
    [Fact]
    public async Task every_role_signs_in_and_the_server_knows_its_role()
    {
        foreach (var role in Roles.All)
        {
            var employee = await SeedEmployeeAsync("Sara", role);

            var login = await _client.PostAsJsonAsync(
                "/auth/login", new LoginRequest(employee.Login, Password));

            login.StatusCode.Should().Be(HttpStatusCode.OK);
            var setCookie = login.Headers.GetValues("Set-Cookie").Should().ContainSingle().Which;
            setCookie.Should().StartWith($"{AuthCookie.Name}=");
            setCookie.Should().ContainEquivalentOf("httponly");
            setCookie.Should().ContainEquivalentOf("samesite=strict");
            (await login.Content.ReadFromJsonAsync<LoginResponse>()).Should()
                .BeEquivalentTo(new LoginResponse(employee.Id, employee.Name, employee.Role));

            // A following call is answered with this person's role (ADR 0013): the roster-entry
            // route admits the owner and the sales manager and denies the salesperson and the
            // operator (403); the lead-stage route denies only the operator (403, where an
            // admitted role gets 404 for a lead that does not exist).
            var cookie = setCookie.Split(';')[0];
            var rosterEntry = await SendAsync(
                HttpMethod.Post, "/roster-entries", new CreateRosterEntry(null, null, null), cookie);
            var leadStage = await SendAsync(
                HttpMethod.Patch, $"/leads/{Guid.NewGuid()}/stage",
                new MoveStageRequest(Stages.Contacted, null, null), cookie);

            rosterEntry.StatusCode.Should().Be(
                role == Roles.Owner || role == Roles.SalesManager
                    ? HttpStatusCode.UnprocessableEntity
                    : HttpStatusCode.Forbidden);
            leadStage.StatusCode.Should().Be(
                role == Roles.Operator ? HttpStatusCode.Forbidden : HttpStatusCode.NotFound);
        }
    }

    // AC2.2 — the stored value differs from the submitted password; the algorithm's name is
    // waiting on GR-010 and is not asserted.
    [Fact]
    public async Task the_stored_login_is_not_the_plain_password()
    {
        var employee = await SeedEmployeeAsync("Salma", Roles.Salesperson);

        await using var scope = factory.Services.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var stored = await users.FindByEmailAsync(employee.Login);

        stored.Should().NotBeNull();
        var user = stored!;
        user.PasswordHash.Should().NotBeNullOrEmpty();
        user.PasswordHash.Should().NotBe(Password);
        user.PasswordHash.Should().NotContain(Password);
        (await users.CheckPasswordAsync(user, Password)).Should().BeTrue();
    }

    // AC2.3 — 401 and no data: the body is the error shape only, never the seeded roster.
    [Fact]
    public async Task a_call_with_no_cookie_answers_401_with_no_data()
    {
        await SeedShiftsAsync();
        var rostered = await SeedEmployeeAsync("Karim", Roles.Salesperson);
        int leaveCountBefore;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
            await new RosterEntryRepository(db).AddAsync(
                RosterEntry.Create(rostered.Id, new DateOnly(2027, 1, 4), Seeder.FirstShiftId));
            leaveCountBefore = await db.LeaveRequests.AsNoTracking().CountAsync();
        }

        var roster = await SendAsync(HttpMethod.Get, "/roster?week=2027-01-04", body: null, cookie: null);

        roster.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        roster.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
        var rosterBody = await roster.Content.ReadAsStringAsync();
        rosterBody.Should().NotContain(rostered.Name);
        rosterBody.Should().NotContain(rostered.Id.ToString());
        rosterBody.Should().NotContain("entries");
        var error = JsonSerializer.Deserialize<ApiErrorResponse>(rosterBody, WebJson)!.Errors
            .Should().ContainSingle().Which;
        error.Field.Should().Be("authorization");
        error.Code.Should().Be("unauthenticated");

        // Any route answers the same 401, and a write is not carried out.
        var leave = await SendAsync(
            HttpMethod.Post, "/leave-requests", new CreateLeaveRequest("2027-01-04", "2027-01-04"), cookie: null);
        leave.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await leave.Content.ReadAsStringAsync()).Should().Be(rosterBody);

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
            // The refused write stored nothing: the count is what it was before the call (the
            // seed's own approved leave stays, ADR 0025).
            (await db.LeaveRequests.AsNoTracking().CountAsync()).Should().Be(leaveCountBefore);
        }
    }

    // AC2.4 (ADR 0013 deny row; ADR 0018: 403 never names a record)
    [Fact]
    public async Task a_role_the_matrix_denies_is_refused_with_403_before_the_data()
    {
        var salesperson = await SeedEmployeeAsync("Karim", Roles.Salesperson);
        var operatorEmployee = await SeedEmployeeAsync("Rahim", Roles.Operator);
        var lead = await SeedLeadOwnedByAsync(salesperson);
        var move = new MoveStageRequest(Stages.Contacted, null, null);

        var refused = await SendAsync(
            HttpMethod.Patch, $"/leads/{lead.Id}/stage", move, await LoginCookieAsync(operatorEmployee));

        refused.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        var error = (await refused.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Errors
            .Should().ContainSingle().Which;
        error.Field.Should().Be("authorization");
        error.Code.Should().Be("forbidden");

        // The lead was not touched.
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
            var read = await db.Leads.AsNoTracking().SingleAsync(l => l.Id == lead.Id);
            read.Should().BeEquivalentTo(new { Stage = Stages.New });
        }

        // Refused before the data: the same call for a lead that does not exist is also 403,
        // not 404 — the policy runs before any lookup and the body is the same.
        var missing = await SendAsync(
            HttpMethod.Patch, $"/leads/{Guid.NewGuid()}/stage", move, await LoginCookieAsync(operatorEmployee));
        missing.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await missing.Content.ReadAsStringAsync()).Should().Be(await refused.Content.ReadAsStringAsync());
    }

    // AC2.5
    [Fact]
    public async Task a_wrong_password_and_an_unknown_email_answer_identically()
    {
        var employee = await SeedEmployeeAsync("Salma", Roles.Salesperson);
        var unknownEmail = $"nobody-{Guid.NewGuid():N}@sutolitees.test";

        var wrongPassword = await _client.PostAsJsonAsync(
            "/auth/login", new LoginRequest(employee.Login, "Not-The-Right-One1!"));
        var unknown = await _client.PostAsJsonAsync(
            "/auth/login", new LoginRequest(unknownEmail, "Not-The-Right-One1!"));

        wrongPassword.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        unknown.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        wrongPassword.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
        unknown.Content.Headers.ContentType?.MediaType.Should().Be("application/json");

        // Same status and body bytes.
        var wrongBody = await wrongPassword.Content.ReadAsStringAsync();
        var unknownBody = await unknown.Content.ReadAsStringAsync();
        wrongBody.Should().Be(unknownBody);
        wrongBody.Should().NotContain(employee.Login);
        wrongBody.Should().NotContain(employee.Name);
        var error = JsonSerializer.Deserialize<ApiErrorResponse>(wrongBody, WebJson)!.Errors
            .Should().ContainSingle().Which;
        error.Field.Should().Be("authorization");
        error.Code.Should().Be("unauthenticated");

        wrongPassword.Headers.Contains("Set-Cookie").Should().BeFalse();
        unknown.Headers.Contains("Set-Cookie").Should().BeFalse();
    }

    // AC2.6 — the check runs on the server: a direct HTTP call with a denied role's cookie is
    // refused the same way, and the retired header or a forged cookie grants nothing.
    [Fact]
    public async Task the_same_call_without_a_browser_is_refused_identically()
    {
        await SeedShiftsAsync();
        var salesperson = await SeedEmployeeAsync("Karim", Roles.Salesperson);
        var owner = await SeedEmployeeAsync("Tareq", Roles.Owner);
        var entry = new CreateRosterEntry(
            owner.Id.ToString(), "2027-01-04", Seeder.FirstShiftId.ToString());

        var refused = await SendAsync(
            HttpMethod.Post, "/roster-entries", entry, await LoginCookieAsync(salesperson));

        refused.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        var refusedBody = await refused.Content.ReadAsStringAsync();
        var error = JsonSerializer.Deserialize<ApiErrorResponse>(refusedBody, WebJson)!.Errors
            .Should().ContainSingle().Which;
        error.Field.Should().Be("authorization");
        error.Code.Should().Be("forbidden");

        // The same call made again answers byte for byte the same.
        var again = await SendAsync(
            HttpMethod.Post, "/roster-entries", entry, await LoginCookieAsync(salesperson));
        (await again.Content.ReadAsStringAsync()).Should().Be(refusedBody);

        // No credential, the retired X-Employee-Id header naming the owner, and a forged cookie
        // all answer the same 401.
        var noCredential = await SendAsync(HttpMethod.Post, "/roster-entries", entry, cookie: null);

        var withRetiredHeader = new HttpRequestMessage(HttpMethod.Post, "/roster-entries")
        {
            Content = JsonContent.Create(entry),
        };
        withRetiredHeader.Headers.Add("X-Employee-Id", owner.Id.ToString());
        var retiredHeader = await _client.SendAsync(withRetiredHeader);

        var forgedCookie = await SendAsync(
            HttpMethod.Post, "/roster-entries", entry, $"{AuthCookie.Name}=not-a-token");

        noCredential.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        retiredHeader.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        forgedCookie.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var noCredentialBody = await noCredential.Content.ReadAsStringAsync();
        (await retiredHeader.Content.ReadAsStringAsync()).Should().Be(noCredentialBody);
        (await forgedCookie.Content.ReadAsStringAsync()).Should().Be(noCredentialBody);

        // No entry was stored by any of the refused calls.
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        (await db.RosterEntries.AsNoTracking().CountAsync(r => r.EmployeeId == owner.Id)).Should().Be(0);
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method, string path, object? body, string? cookie)
    {
        // ADR 0023: a signed-in caller logs in through POST /auth/login and carries the cookie —
        // the X-Employee-Id header is retired.
        var request = new HttpRequestMessage(method, path);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body, body.GetType());
        }

        if (cookie is not null)
        {
            request.Headers.Add("Cookie", cookie);
        }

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

    private async Task<Lead> SeedLeadOwnedByAsync(Employee owner)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        var customer = Customer.Create("Dhaka Garments Ltd");
        await new CustomerRepository(db).AddAsync(customer);
        var lead = Lead.Create(
            customer.Id, owner.Id, 300, "M, L", "white", new DateOnly(2027, 1, 14), DateTimeOffset.UnixEpoch);
        await new LeadRepository(db).AddAsync(lead);
        return lead;
    }
}
