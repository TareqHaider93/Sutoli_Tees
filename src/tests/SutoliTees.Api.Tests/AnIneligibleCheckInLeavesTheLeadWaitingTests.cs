using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Auth;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Notifications;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// AC18.2, AC18.5: a checking-in salesperson who is on approved leave is ineligible, so the
/// waiting lead keeps waiting and gets no owner and no assignment notice.
/// </summary>
public sealed class AnIneligibleCheckInLeavesTheLeadWaitingTests(SqliteApiFactory factory)
    : IClassFixture<SqliteApiFactory>
{
    private readonly HttpClient _client = ApiTestOffice.Client(factory);

    [Fact]
    public async Task an_ineligible_check_in_releases_nothing()
    {
        var day = new DateOnly(2027, 2, 9);
        await ApiTestOffice.SeedShiftsAsync(factory);
        factory.Clock.Set(new DateTimeOffset(2027, 2, 9, 5, 0, 0, TimeSpan.Zero));
        var owner = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        await ApiTestOffice.SeedEmployeeAsync(factory, "Rina", Roles.SalesManager);
        var absent = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.RosterAsync(factory, absent.Id, day);
        await ApiTestOffice.SeedLeaveAsync(factory, absent.Id, day, day, approve: true);

        var created = await ApiTestOffice.PostAsync(
            _client, "/leads", owner, new CreateLeadRequest("Still Waiting Co", 20, "M, L", "white", "2027-03-01"));
        created.StatusCode.Should().Be(HttpStatusCode.Created);
        var waiting = (await created.Content.ReadFromJsonAsync<LeadResponse>())!;
        waiting.OwnerName.Should().BeNull();

        var checkIn = await ApiTestOffice.PostAsync(_client, "/attendance/check-in", absent);
        checkIn.StatusCode.Should().Be(HttpStatusCode.Created);

        (await ApiTestOffice.FindLeadAsync(factory, waiting.Id))!.OwnerEmployeeId.Should().BeNull();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        (await db.Notifications.AsNoTracking()
            .CountAsync(n => n.LeadId == waiting.Id && n.Kind == NotificationKinds.Assigned)).Should().Be(0);
    }
}
