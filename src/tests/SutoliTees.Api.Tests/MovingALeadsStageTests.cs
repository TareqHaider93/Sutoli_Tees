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
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// <c>PATCH /leads/{id}/stage</c> through the real application on SQLite. The scope rule is a
/// WHERE clause and the stage rule a check constraint, so SQLite hides neither.
/// </summary>
public sealed class MovingALeadsStageTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    // AC6.1
    [Fact]
    public async Task the_owner_moves_a_new_lead_to_contacted()
    {
        var (owner, lead) = await SeedLeadAsync();

        var response = await MoveAsync(lead, owner, new MoveStageRequest(Stages.Contacted, null, null));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<LeadResponse>()).Should().BeEquivalentTo(new { Stage = Stages.Contacted });
    }

    // AC7.3
    [Fact]
    public async Task a_lead_moved_to_lost_answers_with_its_reason()
    {
        var (owner, lead) = await SeedLeadAsync();

        var response = await MoveAsync(lead, owner, new MoveStageRequest(Stages.Lost, "Chose a cheaper printer", null));

        (await response.Content.ReadFromJsonAsync<LeadResponse>())!.LostReason.Should().Be("Chose a cheaper printer");
    }

    // AC4.1
    [Fact]
    public async Task another_salesperson_moving_a_lead_gets_404()
    {
        var (_, lead) = await SeedLeadAsync();
        var someoneElse = await SeedSalespersonAsync();

        var response = await MoveAsync(lead, someoneElse, new MoveStageRequest(Stages.Contacted, null, null));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // AC4.2
    [Fact]
    public async Task a_missing_lead_and_another_salespersons_lead_answer_with_the_same_body()
    {
        var (_, lead) = await SeedLeadAsync();
        var someoneElse = await SeedSalespersonAsync();
        var move = new MoveStageRequest(Stages.Contacted, null, null);

        var notYours = await MoveAsync(lead, someoneElse, move);
        var missing = await MoveAsync(Guid.NewGuid(), someoneElse, move);

        notYours.StatusCode.Should().Be(missing.StatusCode);
        (await notYours.Content.ReadAsStringAsync()).Should().Be(await missing.Content.ReadAsStringAsync());
    }

    // AC6.6
    [Fact]
    public async Task the_database_refuses_a_stage_outside_the_five()
    {
        await SeedLeadAsync();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();

        var write = () => db.Database.ExecuteSqlRawAsync("UPDATE leads SET stage = 'closed'");

        await write.Should().ThrowAsync<Exception>().WithMessage("*CHECK constraint failed*ck_leads_stage*");
    }

    // GR-056 (ADR 0019): a won lead always carries an amount, so the database refuses won with none.
    [Fact]
    public async Task the_database_refuses_a_won_lead_with_no_amount()
    {
        var (_, leadId) = await SeedLeadAsync();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();

        // One row only: the class shares one database and another test leaves a lost lead in it.
        var write = () => db.Database.ExecuteSqlInterpolatedAsync($"UPDATE leads SET stage = 'won', amount = NULL WHERE id = {leadId}");

        await write.Should().ThrowAsync<Exception>().WithMessage("*CHECK constraint failed*ck_leads_amount*");
    }

    // GR-046 (ADR 0017): a lead's quantity is a whole number of 1 or more, no maximum.
    [Fact]
    public async Task the_database_refuses_a_quantity_below_one()
    {
        await SeedLeadAsync();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();

        var write = () => db.Database.ExecuteSqlRawAsync("UPDATE leads SET quantity = 0");

        await write.Should().ThrowAsync<Exception>().WithMessage("*CHECK constraint failed*ck_leads_quantity*");
    }

    // GR-021 / ADR 0013: a sales manager may move a lead of their own team; a lead outside
    // their team answers 404 (ADR 0012).
    [Fact]
    public async Task a_manager_moves_a_teams_lead_and_a_lead_outside_the_team_answers_404()
    {
        var manager = await SeedEmployeeAsync("Rina", Roles.SalesManager);
        var team = await SeedEmployeeAsync("Karim", Roles.Salesperson, managerEmployeeId: manager.Id);
        var outsideTeam = await SeedEmployeeAsync("Salma", Roles.Salesperson);
        var teamLead = await SeedLeadOwnedByAsync(team);
        var outsideLead = await SeedLeadOwnedByAsync(outsideTeam);

        var mine = await MoveAsync(teamLead, manager, new MoveStageRequest(Stages.Contacted, null, null));
        var notMine = await MoveAsync(outsideLead, manager, new MoveStageRequest(Stages.Contacted, null, null));

        mine.StatusCode.Should().Be(HttpStatusCode.OK);
        (await mine.Content.ReadFromJsonAsync<LeadResponse>()).Should().BeEquivalentTo(new { Stage = Stages.Contacted });
        notMine.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ADR 0012: the owner sees and may move every lead.
    [Fact]
    public async Task an_owner_moves_any_lead()
    {
        var owner = await SeedEmployeeAsync("Tareq", Roles.Owner);
        var salesperson = await SeedSalespersonAsync();
        var lead = await SeedLeadOwnedByAsync(salesperson);

        var response = await MoveAsync(lead, owner, new MoveStageRequest(Stages.Contacted, null, null));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<LeadResponse>()).Should().BeEquivalentTo(new { Stage = Stages.Contacted });
    }

    // GR-012 / ADR 0018: an operator is denied the route itself — 403, not 404.
    [Fact]
    public async Task an_operator_moving_a_leads_stage_gets_403()
    {
        var operatorEmployee = await SeedEmployeeAsync("Rahim", Roles.Operator);
        var salesperson = await SeedSalespersonAsync();
        var lead = await SeedLeadOwnedByAsync(salesperson);

        var response = await MoveAsync(lead, operatorEmployee, new MoveStageRequest(Stages.Contacted, null, null));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // GR-056 (ADR 0019): a move to won with no amount answers 422 naming amount.
    [Fact]
    public async Task a_move_to_won_without_an_amount_answers_422_naming_amount()
    {
        var (owner, leadId) = await SeedLeadAsync();
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
            var leads = new LeadRepository(db);
            var lead = await leads.GetVisibleForUpdateAsync(leadId, Caller.Of(owner));
            lead.MoveTo(Stages.Contacted, null, null, DateTimeOffset.UnixEpoch);
            lead.MoveTo(Stages.Quotation, null, null, DateTimeOffset.UnixEpoch);
            await leads.SaveAsync();
        }

        var response = await MoveAsync(leadId, owner, new MoveStageRequest(Stages.Won, null, null));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var body = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
        body!.Errors.Should().ContainSingle().Which.Should()
            .BeEquivalentTo(new { Field = "amount", Code = "required" });
    }

    private async Task<HttpResponseMessage> MoveAsync(Guid leadId, Employee caller, MoveStageRequest move)
    {
        // ADR 0023: a signed-in caller logs in through POST /auth/login and carries the cookie —
        // the X-Employee-Id header is retired.
        var request = new HttpRequestMessage(HttpMethod.Patch, $"/leads/{leadId}/stage") { Content = JsonContent.Create(move) };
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

    private Task<Employee> SeedSalespersonAsync() => SeedEmployeeAsync("Salma", Roles.Salesperson);

    private async Task<Employee> SeedEmployeeAsync(string name, string role, Guid? managerEmployeeId = null)
    {
        var email = $"{name.ToLowerInvariant()}-{Guid.NewGuid():N}@sutolitees.test";
        var employee = Employee.Create(name, role, isSenior: false, login: email, managerEmployeeId: managerEmployeeId);
        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<EmployeeRepository>().AddAsync(employee);

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser { UserName = email, Email = email, EmployeeId = employee.Id };
        var created = await users.CreateAsync(user, Password);
        created.Succeeded.Should().BeTrue();
        return employee;
    }

    private const string Password = "Sutoli-Tees1!";

    private async Task<(Employee Owner, Guid LeadId)> SeedLeadAsync()
    {
        var owner = await SeedSalespersonAsync();
        return (owner, await SeedLeadOwnedByAsync(owner));
    }

    private async Task<Guid> SeedLeadOwnedByAsync(Employee owner)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();

        var customer = Customer.Create("Dhaka Garments Ltd");
        await new CustomerRepository(db).AddAsync(customer);
        var lead = Lead.Create(customer.Id, owner.Id, 300, "M, L, XL", "white, black", new DateOnly(2027, 1, 14), DateTimeOffset.UnixEpoch);
        await new LeadRepository(db).AddAsync(lead);
        return lead.Id;
    }
}
