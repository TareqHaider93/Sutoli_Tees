using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using SutoliTees.Auth;
using SutoliTees.Contracts;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// <c>GET /reports/leads?month=</c> through the real application on SQLite (ADR 0025): per
/// salesperson won / open / lost counts for the Dhaka month a lead's stage last changed in
/// (GR-029), zero rows kept, team scope for a sales manager (ADR 0012), and the month's whole
/// first-contact list with its speed text. Each test gives its salespeople to its own manager so
/// the shared class database never mixes teams.
/// </summary>
public sealed class TheLeadReportTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private readonly HttpClient _client = ApiTestOffice.Client(factory);

    // AC22.1, AC22.2, AC22.3, AC22.6, AC23.1, AC23.2
    [Fact]
    public async Task the_report_gives_won_open_and_lost_per_salesperson_with_zero_rows_and_team_scope()
    {
        var owner = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        var manager = await ApiTestOffice.SeedEmployeeAsync(factory, "Rina", Roles.SalesManager);
        var karim = await ApiTestOffice.SeedEmployeeAsync(
            factory, "Karim", Roles.Salesperson, isSenior: true, managerEmployeeId: manager.Id);
        var nabila = await ApiTestOffice.SeedEmployeeAsync(
            factory, "Nabila", Roles.Salesperson, managerEmployeeId: manager.Id);
        var outside = await ApiTestOffice.SeedEmployeeAsync(factory, "Salma", Roles.Salesperson, isSenior: true);
        var deadline = new DateOnly(2027, 3, 10);
        var createdAt = new DateTimeOffset(2027, 1, 4, 5, 0, 0, TimeSpan.Zero);

        var won = await ApiTestOffice.SeedLeadAsync(factory, "Report Won Co", karim.Id, 20, deadline, createdAt);
        await ApiTestOffice.WalkLeadToAsync(
            factory, won, Stages.Won, new DateTimeOffset(2027, 1, 10, 5, 0, 0, TimeSpan.Zero), amount: 500000m);
        var contacted = await ApiTestOffice.SeedLeadAsync(factory, "Report Contacted Co", karim.Id, 20, deadline, createdAt);
        await ApiTestOffice.WalkLeadToAsync(
            factory, contacted, Stages.Contacted, new DateTimeOffset(2027, 1, 12, 5, 0, 0, TimeSpan.Zero));
        var quotation = await ApiTestOffice.SeedLeadAsync(factory, "Report Quotation Co", karim.Id, 20, deadline, createdAt);
        await ApiTestOffice.WalkLeadToAsync(
            factory, quotation, Stages.Quotation, new DateTimeOffset(2027, 1, 13, 5, 0, 0, TimeSpan.Zero));
        var lost = await ApiTestOffice.SeedLeadAsync(factory, "Report Lost Co", karim.Id, 20, deadline, createdAt);
        await ApiTestOffice.WalkLeadToAsync(
            factory, lost, Stages.Lost, new DateTimeOffset(2027, 1, 14, 5, 0, 0, TimeSpan.Zero));
        var outsideWon = await ApiTestOffice.SeedLeadAsync(factory, "Report Outside Co", outside.Id, 20, deadline, createdAt);
        await ApiTestOffice.WalkLeadToAsync(
            factory, outsideWon, Stages.Won, new DateTimeOffset(2027, 1, 11, 5, 0, 0, TimeSpan.Zero), amount: 100000m);

        var asManager = await ReportAsync("2027-01", manager);

        asManager.Month.Should().Be("2027-01");
        asManager.Salespeople.Select(r => r.EmployeeId).Should().BeEquivalentTo(new[] { karim.Id, nabila.Id });
        asManager.Salespeople.Should().ContainSingle(r => r.EmployeeId == karim.Id).Which
            .Should().BeEquivalentTo(new { Name = "Karim", Won = 1, Open = 2, Lost = 1 });
        asManager.Salespeople.Should().ContainSingle(r => r.EmployeeId == nabila.Id).Which
            .Should().BeEquivalentTo(new { Name = "Nabila", Won = 0, Open = 0, Lost = 0 });

        // The owner's view is wider: the outside salesperson is listed too (ADR 0012).
        var asOwner = await ReportAsync("2027-01", owner);
        asOwner.Salespeople.Should().ContainSingle(r => r.EmployeeId == outside.Id).Which.Won.Should().Be(1);
        asOwner.Salespeople.Should().ContainSingle(r => r.EmployeeId == karim.Id).Which.Won.Should().Be(1);
    }

    // AC22.5, GR-029 — a lead belongs to the month its stage last changed in, not the month it was created.
    [Fact]
    public async Task a_lead_is_counted_in_the_month_its_stage_last_changed_not_the_month_it_was_created()
    {
        var manager = await ApiTestOffice.SeedEmployeeAsync(factory, "RinaTwo", Roles.SalesManager);
        var karim = await ApiTestOffice.SeedEmployeeAsync(
            factory, "KarimTwo", Roles.Salesperson, isSenior: true, managerEmployeeId: manager.Id);
        var leadId = await ApiTestOffice.SeedLeadAsync(
            factory,
            "Month Attribution Co",
            karim.Id,
            20,
            new DateOnly(2027, 3, 10),
            new DateTimeOffset(2026, 12, 20, 5, 0, 0, TimeSpan.Zero));
        await ApiTestOffice.WalkLeadToAsync(
            factory, leadId, Stages.Won, new DateTimeOffset(2027, 1, 10, 5, 0, 0, TimeSpan.Zero), amount: 100000m);

        var december = await ReportAsync("2026-12", manager);
        var january = await ReportAsync("2027-01", manager);

        december.Salespeople.Should().ContainSingle().Which
            .Should().BeEquivalentTo(new { Name = "KarimTwo", Won = 0, Open = 0, Lost = 0 });
        december.FirstContacts.Should().BeEmpty();

        january.Salespeople.Should().ContainSingle().Which.Won.Should().Be(1);
        january.FirstContacts.Should().ContainSingle(f => f.LeadId == leadId)
            .Which.Speed.Should().NotBeNull();
    }

    // AC23.1, AC23.2, AC23.3, AC23.4 — the never-contacted lead stays in the list with no speed;
    // the contacted lead shows the working time from assignment to first contact.
    [Fact]
    public async Task the_month_first_contacts_keep_never_contacted_leads_with_no_speed()
    {
        var manager = await ApiTestOffice.SeedEmployeeAsync(factory, "RinaThree", Roles.SalesManager);
        var karim = await ApiTestOffice.SeedEmployeeAsync(
            factory, "KarimThree", Roles.Salesperson, isSenior: true, managerEmployeeId: manager.Id);
        var assignedAt = new DateTimeOffset(2027, 1, 17, 4, 30, 0, TimeSpan.Zero); // Sunday mid-shift
        var contactedLead = await ApiTestOffice.SeedLeadAsync(
            factory, "Aaa Speed Co", karim.Id, 20, new DateOnly(2027, 3, 10), assignedAt);
        await ApiTestOffice.WalkLeadToAsync(
            factory, contactedLead, Stages.Contacted, new DateTimeOffset(2027, 1, 17, 6, 0, 0, TimeSpan.Zero));
        var waitingLead = await ApiTestOffice.SeedLeadAsync(
            factory, "Bbb Waiting Co", karim.Id, 20, new DateOnly(2027, 3, 10), assignedAt);

        var report = await ReportAsync("2027-01", manager);

        report.FirstContacts.Select(f => f.LeadId).Should().Equal(contactedLead, waitingLead);
        report.FirstContacts[0].Should().BeEquivalentTo(new
        {
            LeadId = contactedLead,
            CustomerName = "Aaa Speed Co",
            Speed = "1 hour 30 minutes",
        });
        report.FirstContacts[1].Should().BeEquivalentTo(new
        {
            LeadId = waitingLead,
            CustomerName = "Bbb Waiting Co",
            Speed = (string?)null,
        });
    }

    // AC24.7, ADR 0025 — a missing month is the current Dhaka month; a bad one answers 422 naming month.
    [Fact]
    public async Task a_missing_month_is_the_current_dhaka_month_and_a_bad_one_answers_422()
    {
        var manager = await ApiTestOffice.SeedEmployeeAsync(factory, "RinaFour", Roles.SalesManager);
        factory.Clock.Set(new DateTimeOffset(2027, 1, 15, 5, 0, 0, TimeSpan.Zero));

        var response = await ApiTestOffice.GetAsync(_client, "/reports/leads", manager);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<LeadReportResponse>())!.Month.Should().Be("2027-01");

        var bad = await ApiTestOffice.GetAsync(_client, "/reports/leads?month=2026-13", manager);
        bad.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var error = (await bad.Content.ReadFromJsonAsync<SutoliTees.Common.ApiErrorResponse>())!.Errors
            .Should().ContainSingle().Which;
        error.Field.Should().Be("month");
        error.Code.Should().Be("out_of_range");
    }

    // GR-012 / ADR 0013 — a salesperson and an operator are denied the route; no cookie is 401.
    [Fact]
    public async Task a_salesperson_or_operator_reading_the_report_gets_403_and_no_cookie_gets_401()
    {
        var salesperson = await ApiTestOffice.SeedEmployeeAsync(factory, "KarimFive", Roles.Salesperson);
        var operatorEmployee = await ApiTestOffice.SeedEmployeeAsync(factory, "RahimFive", Roles.Operator);

        (await ApiTestOffice.GetAsync(_client, "/reports/leads?month=2027-01", salesperson)).StatusCode
            .Should().Be(HttpStatusCode.Forbidden);
        (await ApiTestOffice.GetAsync(_client, "/reports/leads?month=2027-01", operatorEmployee)).StatusCode
            .Should().Be(HttpStatusCode.Forbidden);
        (await ApiTestOffice.GetAsync(_client, "/reports/leads?month=2027-01", caller: null)).StatusCode
            .Should().Be(HttpStatusCode.Unauthorized);
    }

    private async Task<LeadReportResponse> ReportAsync(string? month, Employee caller)
    {
        var path = month is null ? "/reports/leads" : $"/reports/leads?month={month}";
        var response = await ApiTestOffice.GetAsync(_client, path, caller);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return (await response.Content.ReadFromJsonAsync<LeadReportResponse>())!;
    }
}
