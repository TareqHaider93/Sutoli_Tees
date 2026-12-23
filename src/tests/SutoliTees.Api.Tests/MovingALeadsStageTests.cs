using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Auth;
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

        var response = await MoveAsync(lead, owner, new MoveStageRequest(Stages.Contacted, null));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<LeadResponse>()).Should().BeEquivalentTo(new { Stage = Stages.Contacted });
    }

    // AC7.3
    [Fact]
    public async Task a_lead_moved_to_lost_answers_with_its_reason()
    {
        var (owner, lead) = await SeedLeadAsync();

        var response = await MoveAsync(lead, owner, new MoveStageRequest(Stages.Lost, "Chose a cheaper printer"));

        (await response.Content.ReadFromJsonAsync<LeadResponse>())!.LostReason.Should().Be("Chose a cheaper printer");
    }

    // AC4.1
    [Fact]
    public async Task another_salesperson_moving_a_lead_gets_404()
    {
        var (_, lead) = await SeedLeadAsync();
        var someoneElse = await SeedSalespersonAsync();

        var response = await MoveAsync(lead, someoneElse, new MoveStageRequest(Stages.Contacted, null));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // AC4.2
    [Fact]
    public async Task a_missing_lead_and_another_salespersons_lead_answer_with_the_same_body()
    {
        var (_, lead) = await SeedLeadAsync();
        var someoneElse = await SeedSalespersonAsync();
        var move = new MoveStageRequest(Stages.Contacted, null);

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

    private Task<HttpResponseMessage> MoveAsync(Guid leadId, Employee caller, MoveStageRequest move)
    {
        var request = new HttpRequestMessage(HttpMethod.Patch, $"/leads/{leadId}/stage") { Content = JsonContent.Create(move) };
        request.Headers.Add(CallerResolver.Header, caller.Id.ToString());
        return _client.SendAsync(request);
    }

    private async Task<Employee> SeedSalespersonAsync()
    {
        var employee = Employee.Create("Salma", Roles.Salesperson, isSenior: false, login: $"salma-{Guid.NewGuid():N}");
        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<EmployeeRepository>().AddAsync(employee);
        return employee;
    }

    private async Task<(Employee Owner, Guid LeadId)> SeedLeadAsync()
    {
        var owner = await SeedSalespersonAsync();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();

        var customer = Customer.Create("Dhaka Garments Ltd");
        await new CustomerRepository(db).AddAsync(customer);
        var lead = Lead.Create(customer.Id, owner.Id, 300, "M, L, XL", "white, black", new DateOnly(2027, 1, 14), DateTimeOffset.UnixEpoch);
        await new LeadRepository(db).AddAsync(lead);
        return (owner, lead.Id);
    }
}
