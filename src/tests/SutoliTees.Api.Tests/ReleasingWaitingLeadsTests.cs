using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Notifications;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// AC18.4, AC18.6: a waiting lead is given out when an eligible salesperson checks in, longest
/// waiting first (ADR 0017 GR-051). Each scenario uses its own Dhaka day, so the eligible
/// salesperson of one never becomes a candidate in the other.
/// </summary>
public sealed class ReleasingWaitingLeadsTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private readonly HttpClient _client = ApiTestOffice.Client(factory);

    // AC18.4 — a lead waits (nobody eligible), the rostered salesperson checks in through the
    // real route, and the lead is given to them with the assignment notice.
    [Fact]
    public async Task an_eligible_check_in_releases_the_waiting_lead()
    {
        var day = new DateOnly(2027, 2, 7);
        var (owner, _) = await ArrangeDayAsync(day);
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.RosterAsync(factory, karim.Id, day);

        var created = await ApiTestOffice.PostAsync(
            _client, "/leads", owner, new CreateLeadRequest("Wait Release Co", 20, "M, L", "white", "2027-03-01"));
        created.StatusCode.Should().Be(HttpStatusCode.Created);
        var waiting = (await created.Content.ReadFromJsonAsync<LeadResponse>())!;
        waiting.OwnerName.Should().BeNull();

        var checkIn = await ApiTestOffice.PostAsync(_client, "/attendance/check-in", karim);
        checkIn.StatusCode.Should().Be(HttpStatusCode.Created);
        (await checkIn.Content.ReadFromJsonAsync<AttendanceResponse>())!.EmployeeId.Should().Be(karim.Id);

        var read = await ApiTestOffice.GetAsync(_client, $"/leads?id={waiting.Id}", owner);
        var released = (await read.Content.ReadFromJsonAsync<PageResult<LeadResponse>>())!.Items.Should().ContainSingle().Which;
        released.OwnerName.Should().Be("Karim");
        released.Owners.Should().ContainSingle().Which.OwnerName.Should().Be("Karim");

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        var notice = await db.Notifications.AsNoTracking()
            .SingleAsync(n => n.LeadId == waiting.Id && n.Kind == NotificationKinds.Assigned);
        notice.EmployeeId.Should().Be(karim.Id);
    }

    // AC18.6 — two waiting leads go out longest-waiting first as two eligible salespeople check in.
    [Fact]
    public async Task several_waiting_leads_go_out_longest_waiting_first()
    {
        var day = new DateOnly(2027, 2, 8);
        var (owner, _) = await ArrangeDayAsync(day);
        var first = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        var second = await ApiTestOffice.SeedEmployeeAsync(factory, "Nabila", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.RosterAsync(factory, first.Id, day);
        await ApiTestOffice.RosterAsync(factory, second.Id, day);

        factory.Clock.Set(new DateTimeOffset(2027, 2, 8, 4, 30, 0, TimeSpan.Zero));
        var older = await CreateWaitingLeadAsync(owner, "Waiting Order Oldest Co");
        factory.Clock.Set(new DateTimeOffset(2027, 2, 8, 4, 45, 0, TimeSpan.Zero));
        var newer = await CreateWaitingLeadAsync(owner, "Waiting Order Newer Co");
        factory.Clock.Set(new DateTimeOffset(2027, 2, 8, 5, 0, 0, TimeSpan.Zero));

        (await ApiTestOffice.PostAsync(_client, "/attendance/check-in", first)).StatusCode
            .Should().Be(HttpStatusCode.Created);
        (await ApiTestOffice.PostAsync(_client, "/attendance/check-in", second)).StatusCode
            .Should().Be(HttpStatusCode.Created);

        (await ApiTestOffice.FindLeadAsync(factory, older))!.OwnerEmployeeId.Should().Be(first.Id);
        (await ApiTestOffice.FindLeadAsync(factory, newer))!.OwnerEmployeeId.Should().Be(second.Id);
    }

    private async Task<(Employee Owner, DateTimeOffset Now)> ArrangeDayAsync(DateOnly day)
    {
        await ApiTestOffice.SeedShiftsAsync(factory);
        var now = new DateTimeOffset(day.Year, day.Month, day.Day, 5, 0, 0, TimeSpan.Zero);
        factory.Clock.Set(now);
        var owner = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        await ApiTestOffice.SeedEmployeeAsync(factory, "Rina", Roles.SalesManager);
        return (owner, now);
    }

    private async Task<Guid> CreateWaitingLeadAsync(Employee owner, string customerName)
    {
        var response = await ApiTestOffice.PostAsync(
            _client, "/leads", owner, new CreateLeadRequest(customerName, 20, "M, L", "white", "2027-03-01"));
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var lead = (await response.Content.ReadFromJsonAsync<LeadResponse>())!;
        lead.OwnerName.Should().BeNull();
        return lead.Id;
    }
}
