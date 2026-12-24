using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Auth;
using SutoliTees.Data;
using SutoliTees.Domain.Attendance;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;
using SutoliTees.Domain.Notifications;
using SutoliTees.Jobs;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// AC20, AC21 and ADR 0016 GR-033: the three idempotent duties of <see cref="LeadDeadlineDuties"/>
/// called directly with a pinned clock (the hosted service is registered outside Testing only).
/// Logic-level checks on SQLite; the same-lock concurrency proof belongs to SQL Server (ADR 0010).
/// Each test uses its own Dhaka day so its salespeople never become candidates in another.
/// </summary>
public sealed class ThePerMinuteJobTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    // AC20.1, AC20.6, AC21.2, AC21.3, AC21.7 — assigned 04:30Z, due 06:30Z (two working hours);
    // the job at 06:30Z moves it to the next eligible salesperson and tells the manager.
    [Fact]
    public async Task a_due_lead_moves_to_the_next_eligible_salesperson_and_the_manager_is_told()
    {
        var day = new DateOnly(2027, 2, 14); // Sunday
        await ApiTestOffice.SeedShiftsAsync(factory);
        var rina = await SeedManagerAsync();
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        var nabila = await ApiTestOffice.SeedEmployeeAsync(factory, "Nabila", Roles.Salesperson, isSenior: true);
        var assignedAt = new DateTimeOffset(2027, 2, 14, 4, 30, 0, TimeSpan.Zero);
        var due = new DateTimeOffset(2027, 2, 14, 6, 30, 0, TimeSpan.Zero);
        await ApiTestOffice.PlaceAtWorkAsync(factory, karim.Id, day, assignedAt);
        await ApiTestOffice.PlaceAtWorkAsync(factory, nabila.Id, day, assignedAt);
        var leadId = await ApiTestOffice.SeedLeadAsync(
            factory, "Deadline Move Co", karim.Id, 20, new DateOnly(2027, 3, 10), assignedAt);

        await RunDutiesAsync(due);

        var moved = (await ApiTestOffice.FindLeadAsync(factory, leadId))!;
        moved.Should().BeEquivalentTo(new { Stage = Stages.New, OwnerEmployeeId = (Guid?)nabila.Id });
        var history = await HistoryAsync(leadId);
        history.Select(h => h.OwnerEmployeeId).Should().Equal(karim.Id, nabila.Id);
        history[1].ChangedAt.Should().Be(due);

        var notices = await NoticesAsync(leadId);
        notices.Should().ContainSingle(n => n.Kind == NotificationKinds.Reassigned)
            .Which.EmployeeId.Should().Be(karim.Id);
        notices.Should().ContainSingle(n => n.Kind == NotificationKinds.Assigned)
            .Which.EmployeeId.Should().Be(nabila.Id);
        notices.Should().Contain(n => n.Kind == NotificationKinds.Deadline && n.EmployeeId == rina.Id);

        // AC21.4 — a second run at the same instant does nothing: the new owner is not yet due.
        var noticeCount = notices.Count;
        await RunDutiesAsync(due);

        (await HistoryAsync(leadId)).Should().HaveCount(2);
        (await NoticesAsync(leadId)).Should().HaveCount(noticeCount);
    }

    // AC20.4, AC21.2 — before the deadline the job leaves the lead with its owner.
    [Fact]
    public async Task a_lead_not_yet_due_is_left_with_its_owner()
    {
        var day = new DateOnly(2027, 2, 15); // Monday
        await ApiTestOffice.SeedShiftsAsync(factory);
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        var nabila = await ApiTestOffice.SeedEmployeeAsync(factory, "Nabila", Roles.Salesperson, isSenior: true);
        var assignedAt = new DateTimeOffset(2027, 2, 15, 4, 30, 0, TimeSpan.Zero);
        await ApiTestOffice.PlaceAtWorkAsync(factory, karim.Id, day, assignedAt);
        await ApiTestOffice.PlaceAtWorkAsync(factory, nabila.Id, day, assignedAt);
        var leadId = await ApiTestOffice.SeedLeadAsync(
            factory, "Not Due Co", karim.Id, 20, new DateOnly(2027, 3, 10), assignedAt);

        await RunDutiesAsync(new DateTimeOffset(2027, 2, 15, 6, 29, 0, TimeSpan.Zero));

        (await ApiTestOffice.FindLeadAsync(factory, leadId))!.OwnerEmployeeId.Should().Be(karim.Id);
        (await HistoryAsync(leadId)).Should().ContainSingle();
        (await NoticesAsync(leadId)).Should().BeEmpty();
    }

    // AC21.5 — a lead moved to contacted before its deadline is left alone.
    [Fact]
    public async Task a_contacted_lead_is_left_alone()
    {
        var day = new DateOnly(2027, 2, 16); // Tuesday
        await ApiTestOffice.SeedShiftsAsync(factory);
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        var nabila = await ApiTestOffice.SeedEmployeeAsync(factory, "Nabila", Roles.Salesperson, isSenior: true);
        var assignedAt = new DateTimeOffset(2027, 2, 16, 4, 30, 0, TimeSpan.Zero);
        await ApiTestOffice.PlaceAtWorkAsync(factory, karim.Id, day, assignedAt);
        await ApiTestOffice.PlaceAtWorkAsync(factory, nabila.Id, day, assignedAt);
        var leadId = await ApiTestOffice.SeedLeadAsync(
            factory, "Contacted Co", karim.Id, 20, new DateOnly(2027, 3, 10), assignedAt);
        await ApiTestOffice.WalkLeadToAsync(
            factory, leadId, Stages.Contacted, new DateTimeOffset(2027, 2, 16, 5, 0, 0, TimeSpan.Zero));

        await RunDutiesAsync(new DateTimeOffset(2027, 2, 16, 6, 30, 0, TimeSpan.Zero));

        (await ApiTestOffice.FindLeadAsync(factory, leadId))!.Should()
            .BeEquivalentTo(new { Stage = Stages.Contacted, OwnerEmployeeId = (Guid?)karim.Id });
        (await NoticesAsync(leadId)).Should().BeEmpty();
    }

    // AC20.8, AC21.2 — with nobody else eligible the lead waits with no owner and no new history row.
    [Fact]
    public async Task a_due_lead_with_nobody_else_eligible_waits_with_no_owner()
    {
        var day = new DateOnly(2027, 2, 17); // Wednesday
        await ApiTestOffice.SeedShiftsAsync(factory);
        var rina = await SeedManagerAsync();
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        var assignedAt = new DateTimeOffset(2027, 2, 17, 4, 30, 0, TimeSpan.Zero);
        var due = new DateTimeOffset(2027, 2, 17, 6, 30, 0, TimeSpan.Zero);
        await ApiTestOffice.PlaceAtWorkAsync(factory, karim.Id, day, assignedAt);
        var leadId = await ApiTestOffice.SeedLeadAsync(
            factory, "Nobody Else Co", karim.Id, 20, new DateOnly(2027, 3, 10), assignedAt);

        await RunDutiesAsync(due);

        var waiting = (await ApiTestOffice.FindLeadAsync(factory, leadId))!;
        waiting.Should().BeEquivalentTo(new { Stage = Stages.New, OwnerEmployeeId = (Guid?)null });
        (await HistoryAsync(leadId)).Should().ContainSingle();
        var notices = await NoticesAsync(leadId);
        notices.Should().ContainSingle(n => n.Kind == NotificationKinds.Reassigned)
            .Which.EmployeeId.Should().Be(karim.Id);
        notices.Should().Contain(n => n.Kind == NotificationKinds.Deadline && n.EmployeeId == rina.Id);
        notices.Should().NotContain(n => n.Kind == NotificationKinds.Assigned);
    }

    // ADR 0016 GR-033 — a missed check-out closes at shift end: out, with no check-out moment.
    [Fact]
    public async Task a_missed_checkout_closes_at_shift_end_and_not_before()
    {
        var day = new DateOnly(2027, 2, 18); // Thursday
        await ApiTestOffice.SeedShiftsAsync(factory);
        var operatorEmployee = await ApiTestOffice.SeedEmployeeAsync(factory, "Rahim", Roles.Operator);
        var checkedInAt = new DateTimeOffset(2027, 2, 18, 4, 30, 0, TimeSpan.Zero);
        await ApiTestOffice.CheckInAsync(factory, operatorEmployee.Id, checkedInAt);

        // One minute before the first shift ends (10:00Z = 16:00 Dhaka) the record is still open.
        await RunDutiesAsync(new DateTimeOffset(2027, 2, 18, 9, 59, 0, TimeSpan.Zero));
        (await AttendanceAsync(operatorEmployee.Id)).Should()
            .ContainSingle().Which.CheckedOutAt.Should().BeNull();

        await RunDutiesAsync(new DateTimeOffset(2027, 2, 18, 10, 0, 0, TimeSpan.Zero));
        var closed = (await AttendanceAsync(operatorEmployee.Id)).Should().ContainSingle().Which;
        closed.State.Should().Be(AttendanceStates.Out);
        closed.CheckedOutAt.Should().BeNull();
    }

    // ADR 0020 GR-067 — the missed follow-up notice is written once per lead-date pair, and a
    // closed lead is never noticed.
    [Fact]
    public async Task a_missed_follow_up_is_noticed_once_per_lead_date_pair()
    {
        await ApiTestOffice.SeedShiftsAsync(factory);
        var rina = await SeedManagerAsync();
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        var openLead = await ApiTestOffice.SeedLeadAsync(
            factory, "Follow Up Open Co", null, 20, new DateOnly(2027, 3, 10), new DateTimeOffset(2027, 2, 25, 5, 0, 0, TimeSpan.Zero));
        var closedLead = await ApiTestOffice.SeedLeadAsync(
            factory, "Follow Up Closed Co", karim.Id, 20, new DateOnly(2027, 3, 10), new DateTimeOffset(2027, 2, 25, 5, 0, 0, TimeSpan.Zero));
        await ApiTestOffice.WalkLeadToAsync(
            factory, closedLead, Stages.Lost, new DateTimeOffset(2027, 2, 25, 6, 0, 0, TimeSpan.Zero));
        await SetFollowUpAsync(openLead, "2027-02-25");
        await SetFollowUpAsync(closedLead, "2027-02-25");

        var firstRun = new DateTimeOffset(2027, 2, 28, 5, 0, 0, TimeSpan.Zero); // Sunday
        await RunDutiesAsync(firstRun);

        var first = (await FollowUpNoticesAsync(openLead)).Should().ContainSingle().Which;
        first.EmployeeId.Should().Be(rina.Id);
        first.Body.Should().Contain("2027-02-25");
        (await FollowUpNoticesAsync(closedLead)).Should().BeEmpty();

        // A repeated run at the same instant writes nothing new.
        await RunDutiesAsync(firstRun);
        (await FollowUpNoticesAsync(openLead)).Should().ContainSingle();

        // A later follow-up date, and a run past it, writes a second notice for that new date.
        await SetFollowUpAsync(openLead, "2027-03-01");
        await RunDutiesAsync(new DateTimeOffset(2027, 3, 2, 5, 0, 0, TimeSpan.Zero));

        var both = await FollowUpNoticesAsync(openLead);
        both.Should().HaveCount(2);
        both.Select(n => n.Body).Should().Contain(b => b.Contains("2027-03-01"));
    }

    private async Task<Employee> SeedManagerAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        var existing = await db.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Role == Roles.SalesManager);
        return existing ?? await ApiTestOffice.SeedEmployeeAsync(factory, "Rina", Roles.SalesManager);
    }

    private async Task RunDutiesAsync(DateTimeOffset now)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<LeadDeadlineDuties>().RunOnceAsync(now);
    }

    private async Task<List<OwnershipChange>> HistoryAsync(Guid leadId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        return await db.Set<OwnershipChange>().AsNoTracking()
            .Where(h => h.LeadId == leadId)
            .OrderBy(h => h.Sequence)
            .ToListAsync();
    }

    private async Task<List<Notification>> NoticesAsync(Guid leadId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        return await db.Notifications.AsNoTracking().Where(n => n.LeadId == leadId).ToListAsync();
    }

    private async Task<List<Notification>> FollowUpNoticesAsync(Guid leadId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        return await db.Notifications.AsNoTracking()
            .Where(n => n.LeadId == leadId && n.Kind == NotificationKinds.FollowUp)
            .ToListAsync();
    }

    private async Task<List<Attendance>> AttendanceAsync(Guid employeeId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        return await db.Attendance.AsNoTracking().Where(a => a.EmployeeId == employeeId).ToListAsync();
    }

    private async Task SetFollowUpAsync(Guid leadId, string date)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE leads SET next_follow_up_date = {date} WHERE id = {leadId}");
    }
}
