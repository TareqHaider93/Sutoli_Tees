using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Auth;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;
using SutoliTees.Domain.Targets;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// <c>GET /targets/me</c> through the real application on SQLite (ADR 0025): the caller's own
/// target for the current Dhaka month (null when no row — AC24.3) and the won revenue of their
/// won leads whose stage last changed in that Dhaka month (GR-029, GR-072). Money is plain
/// decimal text: invariant dot, two decimals, no sign or grouping.
/// </summary>
public sealed class TheMonthlyTargetTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private readonly HttpClient _client = ApiTestOffice.Client(factory);

    // AC24.1, AC24.2, AC24.6, AC24.7 — the current Dhaka month's target and the won revenue from
    // the month's won leads only (the previous month's won lead does not count).
    [Fact]
    public async Task the_caller_reads_their_own_months_target_and_won_revenue()
    {
        await ApiTestOffice.SeedShiftsAsync(factory);
        factory.Clock.Set(new DateTimeOffset(2027, 1, 15, 5, 0, 0, TimeSpan.Zero));
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        await AddTargetAsync(karim.Id, "2027-01", 500000m);

        var inMonth = await ApiTestOffice.SeedLeadAsync(
            factory, "Target In Month Co", karim.Id, 20, new DateOnly(2027, 3, 10), new DateTimeOffset(2027, 1, 3, 5, 0, 0, TimeSpan.Zero));
        await ApiTestOffice.WalkLeadToAsync(
            factory, inMonth, Stages.Won, new DateTimeOffset(2027, 1, 10, 5, 0, 0, TimeSpan.Zero), amount: 120000.50m);
        var previousMonth = await ApiTestOffice.SeedLeadAsync(
            factory, "Target Previous Month Co", karim.Id, 20, new DateOnly(2027, 3, 10), new DateTimeOffset(2026, 12, 20, 5, 0, 0, TimeSpan.Zero));
        await ApiTestOffice.WalkLeadToAsync(
            factory, previousMonth, Stages.Won, new DateTimeOffset(2026, 12, 28, 5, 0, 0, TimeSpan.Zero), amount: 999999m);
        var openLead = await ApiTestOffice.SeedLeadAsync(
            factory, "Target Open Co", karim.Id, 20, new DateOnly(2027, 3, 10), new DateTimeOffset(2027, 1, 12, 5, 0, 0, TimeSpan.Zero));

        var response = await ApiTestOffice.GetAsync(_client, "/targets/me", karim);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<MonthlyTargetResponse>()).Should()
            .BeEquivalentTo(new MonthlyTargetResponse("2027-01", "500000.00", "120000.50"));
    }

    // AC24.3 — no target row: the target is null, not zero, while the won revenue is still given.
    [Fact]
    public async Task no_target_row_answers_null_and_the_won_revenue_is_zero_text()
    {
        factory.Clock.Set(new DateTimeOffset(2027, 1, 15, 5, 0, 0, TimeSpan.Zero));
        var nabila = await ApiTestOffice.SeedEmployeeAsync(factory, "Nabila", Roles.Salesperson);

        var response = await ApiTestOffice.GetAsync(_client, "/targets/me", nabila);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<MonthlyTargetResponse>()).Should()
            .BeEquivalentTo(new MonthlyTargetResponse("2027-01", null, "0.00"));
    }

    // ADR 0025 — the Dhaka month boundary: 2026-12-31 18:30Z is 2027-01-01 00:30 Dhaka, so a
    // stage change then belongs to 2027-01, while 17:30Z (23:30 Dhaka) belongs to 2026-12.
    [Fact]
    public async Task the_dhaka_month_boundary_decides_which_month_a_won_lead_counts_in()
    {
        factory.Clock.Set(new DateTimeOffset(2027, 1, 15, 5, 0, 0, TimeSpan.Zero));
        var nabila = await ApiTestOffice.SeedEmployeeAsync(factory, "NabilaBoundary", Roles.Salesperson);
        var newYear = await ApiTestOffice.SeedLeadAsync(
            factory, "Boundary New Year Co", nabila.Id, 20, new DateOnly(2027, 3, 10), new DateTimeOffset(2026, 12, 20, 5, 0, 0, TimeSpan.Zero));
        await ApiTestOffice.WalkLeadToAsync(
            factory, newYear, Stages.Won, new DateTimeOffset(2026, 12, 31, 18, 30, 0, TimeSpan.Zero), amount: 50000m);
        var lastMinute = await ApiTestOffice.SeedLeadAsync(
            factory, "Boundary Last Minute Co", nabila.Id, 20, new DateOnly(2027, 3, 10), new DateTimeOffset(2026, 12, 20, 5, 0, 0, TimeSpan.Zero));
        await ApiTestOffice.WalkLeadToAsync(
            factory, lastMinute, Stages.Won, new DateTimeOffset(2026, 12, 31, 17, 30, 0, TimeSpan.Zero), amount: 70000m);

        var response = await ApiTestOffice.GetAsync(_client, "/targets/me", nabila);

        (await response.Content.ReadFromJsonAsync<MonthlyTargetResponse>())!.WonRevenue.Should().Be("50000.00");
    }

    // ADR 0013 — the owner and the operator are denied the route; no cookie is 401.
    [Fact]
    public async Task the_owner_and_operator_get_403_and_no_cookie_gets_401()
    {
        var owner = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        var operatorEmployee = await ApiTestOffice.SeedEmployeeAsync(factory, "Rahim", Roles.Operator);

        (await ApiTestOffice.GetAsync(_client, "/targets/me", owner)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await ApiTestOffice.GetAsync(_client, "/targets/me", operatorEmployee)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await ApiTestOffice.GetAsync(_client, "/targets/me", caller: null)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ADR 0025 — the database refuses a second target for the same person and month, and a month
    // that is not yyyy-MM (ck_targets_month, the SQLite GLOB branch).
    [Fact]
    public async Task the_database_refuses_a_duplicate_target_and_a_month_that_is_not_yyyy_mm()
    {
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "KarimConstraints", Roles.Salesperson);
        await AddTargetAsync(karim.Id, "2027-02", 100000m);

        async Task DuplicateAsync()
        {
            await using var duplicateScope = factory.Services.CreateAsyncScope();
            var duplicateDb = duplicateScope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
            duplicateDb.Targets.Add(Target.Set(karim.Id, "2027-02", 200000m));
            await duplicateDb.SaveChangesAsync();
        }

        var duplicateError = (await ((Func<Task>)DuplicateAsync).Should().ThrowAsync<DbUpdateException>()).Which;
        duplicateError.InnerException!.Message.Should().Contain("UNIQUE constraint failed");

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        var badMonth = () => db.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE targets SET month = 'February' WHERE employee_id = {karim.Id}");
        await badMonth.Should().ThrowAsync<Exception>().WithMessage("*CHECK constraint failed*ck_targets_month*");
    }

    private async Task AddTargetAsync(Guid employeeId, string month, decimal amount)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        db.Targets.Add(Target.Set(employeeId, month, amount));
        await db.SaveChangesAsync();
    }
}
