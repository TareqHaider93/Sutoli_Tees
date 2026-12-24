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
using SutoliTees.Domain.Leads;
using SutoliTees.Domain.Notifications;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// <c>POST /leads</c> through the real application on SQLite (ADR 0025): the body names the
/// customer rather than identifying it, 201 answers with the stored lead whether it was assigned
/// or waits (AC18.7), and a bad input names its fields. Each test uses its own Dhaka day so the
/// shared database never mixes two tests' eligible salespeople.
/// </summary>
public sealed class CreatingALeadTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private readonly HttpClient _client = ApiTestOffice.Client(factory);

    // AC15.1, AC15.7, AC17.3, AC17.5 — an eligible salesperson is at work; the lead is assigned
    // to exactly one owner, stored with the trimmed customer name, and a notice is written.
    [Fact]
    public async Task a_lead_created_with_an_eligible_salesperson_is_assigned_and_answered_201()
    {
        var now = new DateTimeOffset(2027, 1, 3, 5, 0, 0, TimeSpan.Zero); // Sunday 11:00 Dhaka
        factory.Clock.Set(now);
        await ApiTestOffice.SeedShiftsAsync(factory);
        var caller = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        var karim = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.PlaceAtWorkAsync(factory, karim.Id, new DateOnly(2027, 1, 3), now);

        var response = await PostLeadAsync(
            new CreateLeadRequest("  Uttara Apparels  ", 60, "M, L, XL", "white, black", "2027-02-10"), caller);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var lead = (await response.Content.ReadFromJsonAsync<LeadResponse>())!;
        response.Headers.GetValues("Location").Should().ContainSingle().Which.Should().Be($"/leads/{lead.Id}");
        lead.CustomerName.Should().Be("Uttara Apparels");
        lead.Quantity.Should().Be(60);
        lead.Sizes.Should().Be("M, L, XL");
        lead.Colours.Should().Be("white, black");
        lead.Deadline.Should().Be(new DateOnly(2027, 2, 10));
        lead.Should().BeEquivalentTo(new { Stage = Stages.New, OwnerName = "Karim" });
        lead.Owners.Should().ContainSingle().Which.Should()
            .BeEquivalentTo(new { OwnerName = "Karim", ChangedAt = now });
        lead.Amount.Should().BeNull();

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        (await db.Customers.AsNoTracking().CountAsync(c => c.Name == "Uttara Apparels")).Should().Be(1);
        var notice = await db.Notifications.AsNoTracking().SingleAsync(n => n.LeadId == lead.Id);
        notice.EmployeeId.Should().Be(karim.Id);
        notice.Kind.Should().Be(NotificationKinds.Assigned);
    }

    // AC18.1, AC18.3, AC18.7 — nobody eligible: the lead waits with no owner and no history row,
    // 201 is still the answer, and the sales manager gets the waiting notice.
    [Fact]
    public async Task a_lead_nobody_can_take_waits_with_no_owner_and_the_sales_manager_is_told()
    {
        var now = new DateTimeOffset(2027, 1, 4, 5, 0, 0, TimeSpan.Zero);
        factory.Clock.Set(now);
        await ApiTestOffice.SeedShiftsAsync(factory);
        var caller = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        var rina = await ApiTestOffice.SeedEmployeeAsync(factory, "Rina", Roles.SalesManager);

        var response = await PostLeadAsync(
            new CreateLeadRequest("Mirpur Prints", 300, "L", "blue", "2027-02-12"), caller);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var lead = (await response.Content.ReadFromJsonAsync<LeadResponse>())!;
        lead.Should().BeEquivalentTo(new { Stage = Stages.New, OwnerName = (string?)null });
        lead.Owners.Should().BeEmpty();

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        var stored = await db.Leads.AsNoTracking().SingleAsync(l => l.Id == lead.Id);
        stored.OwnerEmployeeId.Should().BeNull();
        var notice = await db.Notifications.AsNoTracking().SingleAsync(n => n.LeadId == lead.Id);
        notice.EmployeeId.Should().Be(rina.Id);
        notice.Kind.Should().Be(NotificationKinds.Waiting);
    }

    // GR-012 / ADR 0013: an operator is denied the route itself — 403, before any input check.
    [Fact]
    public async Task an_operator_creating_a_lead_gets_403()
    {
        var operatorEmployee = await ApiTestOffice.SeedEmployeeAsync(factory, "Rahim", Roles.Operator);

        var response = await PostLeadAsync(
            new CreateLeadRequest("Banani Fashions", 40, "S", "black", "2027-02-14"), operatorEmployee);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // ADR 0025: a blank customer name answers 422 naming customerName; the other missing fields
    // are named together; a zero quantity and a malformed deadline name their field the same way.
    // A refused draft stores no customer and no lead.
    [Fact]
    public async Task bad_input_answers_422_naming_each_bad_field_and_stores_nothing()
    {
        var caller = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);

        var noName = await PostLeadAsync(
            new CreateLeadRequest("   ", 10, "M", "white", "2027-02-10"), caller);
        noName.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var noNameError = (await noName.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Errors
            .Should().ContainSingle().Which;
        noNameError.Field.Should().Be("customerName");
        noNameError.Code.Should().Be("required");

        var missing = await PostLeadAsync(
            new CreateLeadRequest("Missing Fields Co", null, null, null, null), caller);
        missing.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var missingErrors = (await missing.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Errors;
        missingErrors.Select(e => e.Field).Should().BeEquivalentTo(
            new[] { "quantity", "sizes", "colours", "deadline" });
        missingErrors.Should().OnlyContain(e => e.Code == "required");

        var zero = await PostLeadAsync(
            new CreateLeadRequest("Missing Fields Co", 0, "M", "white", "2027-02-10"), caller);
        zero.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var zeroError = (await zero.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Errors
            .Should().ContainSingle().Which;
        zeroError.Field.Should().Be("quantity");
        zeroError.Code.Should().Be("out_of_range");

        var badDeadline = await PostLeadAsync(
            new CreateLeadRequest("Missing Fields Co", 10, "M", "white", "10/02/2027"), caller);
        badDeadline.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var deadlineError = (await badDeadline.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Errors
            .Should().ContainSingle().Which;
        deadlineError.Field.Should().Be("deadline");
        deadlineError.Code.Should().Be("out_of_range");

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        (await db.Customers.AsNoTracking().CountAsync(c => c.Name == "Missing Fields Co")).Should().Be(0);
    }

    // ADR 0025: the customer is found by its trimmed name, ignoring case, and never duplicated.
    [Fact]
    public async Task the_same_customer_name_is_reused_instead_of_duplicated()
    {
        var now = new DateTimeOffset(2027, 1, 5, 5, 0, 0, TimeSpan.Zero);
        factory.Clock.Set(now);
        await ApiTestOffice.SeedShiftsAsync(factory);
        var caller = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        var nabila = await ApiTestOffice.SeedEmployeeAsync(factory, "Nabila", Roles.Salesperson, isSenior: true);
        await ApiTestOffice.PlaceAtWorkAsync(factory, nabila.Id, new DateOnly(2027, 1, 5), now);

        var first = await PostLeadAsync(
            new CreateLeadRequest("Gulshan Garments", 20, "M", "white", "2027-02-10"), caller);
        var second = await PostLeadAsync(
            new CreateLeadRequest("  gulshan garments ", 30, "L", "black", "2027-02-11"), caller);

        first.StatusCode.Should().Be(HttpStatusCode.Created);
        second.StatusCode.Should().Be(HttpStatusCode.Created);
        var firstLead = (await first.Content.ReadFromJsonAsync<LeadResponse>())!;
        var secondLead = (await second.Content.ReadFromJsonAsync<LeadResponse>())!;
        secondLead.CustomerId.Should().Be(firstLead.CustomerId);
        secondLead.CustomerName.Should().Be("Gulshan Garments");

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        (await db.Customers.AsNoTracking().CountAsync(c => c.Name.ToLower() == "gulshan garments")).Should().Be(1);
    }

    // ADR 0018: no credential is 401 with the one error shape, and nothing is stored.
    [Fact]
    public async Task a_call_with_no_cookie_answers_401()
    {
        var response = await PostLeadAsync(
            new CreateLeadRequest("Ghost Co", 10, "M", "white", "2027-02-10"), caller: null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var error = (await response.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Errors
            .Should().ContainSingle().Which;
        error.Field.Should().Be("authorization");
        error.Code.Should().Be("unauthenticated");
    }

    private Task<HttpResponseMessage> PostLeadAsync(CreateLeadRequest body, Employee? caller) =>
        ApiTestOffice.SendAsync(_client, HttpMethod.Post, "/leads", caller, body);
}
