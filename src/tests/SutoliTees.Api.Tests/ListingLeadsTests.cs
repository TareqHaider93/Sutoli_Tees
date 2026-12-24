using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// <c>GET /leads</c> through the real application on SQLite (ADR 0025): paged, sorted (deadline
/// by default, or quantity), filtered by stage, customer-name search and id, scoped by the
/// caller's role (ADR 0012). Each test searches on its own customer-name prefix so the shared
/// class database never mixes two tests' leads.
/// </summary>
public sealed class ListingLeadsTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private readonly HttpClient _client = ApiTestOffice.Client(factory);
    private static readonly DateTimeOffset Now = new(2027, 1, 3, 5, 0, 0, TimeSpan.Zero);

    // AC22.5, ADR 0025 — no sort means earliest deadline first.
    [Fact]
    public async Task the_default_sort_is_the_earliest_deadline_first()
    {
        var owner = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        await ApiTestOffice.SeedLeadAsync(
            factory, "SortDeadline Late", owner.Id, 10, new DateOnly(2027, 3, 10), Now);
        await ApiTestOffice.SeedLeadAsync(
            factory, "SortDeadline Early", owner.Id, 10, new DateOnly(2027, 2, 1), Now);
        await ApiTestOffice.SeedLeadAsync(
            factory, "SortDeadline Middle", owner.Id, 10, new DateOnly(2027, 2, 20), Now);

        var page = await ListAsync("?search=SortDeadline", owner);

        page.Total.Should().Be(3);
        page.Items.Select(l => l.Deadline).Should().BeInAscendingOrder();
        page.Items.Select(l => l.CustomerName).Should().Equal(
            "SortDeadline Early", "SortDeadline Middle", "SortDeadline Late");
    }

    // ADR 0025 — sort=quantity is largest quantity first.
    [Fact]
    public async Task sort_quantity_lists_the_largest_quantity_first()
    {
        var owner = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        foreach (var (name, quantity) in new[] { ("SortQty Small", 10), ("SortQty Large", 50), ("SortQty Medium", 30) })
        {
            await ApiTestOffice.SeedLeadAsync(factory, name, owner.Id, quantity, new DateOnly(2027, 2, 1), Now);
        }

        var page = await ListAsync("?search=SortQty&sort=quantity", owner);

        page.Items.Select(l => l.Quantity).Should().Equal(50, 30, 10);
    }

    // ADR 0025 — the stage filter keeps only leads in that stage.
    [Fact]
    public async Task the_stage_filter_keeps_only_leads_in_that_stage()
    {
        var owner = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        await ApiTestOffice.SeedLeadAsync(
            factory, "FilterStage New", owner.Id, 10, new DateOnly(2027, 2, 1), Now);
        var contacted = await ApiTestOffice.SeedLeadAsync(
            factory, "FilterStage Contacted", owner.Id, 10, new DateOnly(2027, 2, 1), Now);
        await ApiTestOffice.WalkLeadToAsync(factory, contacted, Stages.Contacted, Now);

        var page = await ListAsync("?search=FilterStage&stage=contacted", owner);

        page.Total.Should().Be(1);
        page.Items.Should().ContainSingle().Which.Should()
            .BeEquivalentTo(new { CustomerName = "FilterStage Contacted", Stage = Stages.Contacted });
    }

    // ADR 0025 — the search finds the customer by part of its name, ignoring case, and a % is literal.
    [Fact]
    public async Task search_finds_the_customer_by_part_of_its_name_and_escapes_wildcards()
    {
        var owner = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        await ApiTestOffice.SeedLeadAsync(
            factory, "SearchName Acme 100% Cotton", owner.Id, 10, new DateOnly(2027, 2, 1), Now);
        await ApiTestOffice.SeedLeadAsync(
            factory, "SearchName Acme 1000 Cotton", owner.Id, 10, new DateOnly(2027, 2, 1), Now);
        await ApiTestOffice.SeedLeadAsync(
            factory, "SearchName Other Mill", owner.Id, 10, new DateOnly(2027, 2, 1), Now);

        var byName = await ListAsync("?search=%20%20acme%20%20", owner);
        var byLiteralPercent = await ListAsync("?search=100%25+cotton", owner);

        byName.Total.Should().Be(2);
        byLiteralPercent.Total.Should().Be(1);
        byLiteralPercent.Items.Should().ContainSingle().Which.CustomerName.Should().Be("SearchName Acme 100% Cotton");
    }

    // ADR 0025 — the id filter names one lead; an unknown id is an empty page, never 404.
    [Fact]
    public async Task the_id_filter_returns_that_lead_or_an_empty_page()
    {
        var owner = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        var wanted = await ApiTestOffice.SeedLeadAsync(
            factory, "IdFilter Wanted", owner.Id, 10, new DateOnly(2027, 2, 1), Now);

        var found = await ListAsync($"?id={wanted}", owner);
        var missing = await ListAsync($"?id={Guid.NewGuid()}", owner);

        found.Total.Should().Be(1);
        found.Items.Should().ContainSingle().Which.Id.Should().Be(wanted);
        missing.Total.Should().Be(0);
        missing.Items.Should().BeEmpty();
    }

    // ADR 0025 — the pager clamps: page 0 is page 1, size 0 is 20, size above 100 is 100.
    [Fact]
    public async Task paging_splits_the_leads_and_clamps_out_of_range_values()
    {
        var owner = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        await ApiTestOffice.SeedLeadAsync(factory, "Paging A", owner.Id, 10, new DateOnly(2027, 2, 1), Now);
        await ApiTestOffice.SeedLeadAsync(factory, "Paging B", owner.Id, 10, new DateOnly(2027, 2, 2), Now);
        await ApiTestOffice.SeedLeadAsync(factory, "Paging C", owner.Id, 10, new DateOnly(2027, 2, 3), Now);

        var first = await ListAsync("?search=Paging&size=2", owner);
        var second = await ListAsync("?search=Paging&size=2&page=2", owner);
        var clampedPage = await ListAsync("?search=Paging&size=2&page=0", owner);
        var clampedSize = await ListAsync("?search=Paging&size=0", owner);
        var hugeSize = await ListAsync("?search=Paging&size=1000", owner);

        first.Total.Should().Be(3);
        first.Page.Should().Be(1);
        first.Size.Should().Be(2);
        first.Items.Should().HaveCount(2);
        second.Items.Should().ContainSingle().Which.CustomerName.Should().Be("Paging C");
        clampedPage.Page.Should().Be(1);
        clampedSize.Size.Should().Be(20);
        hugeSize.Size.Should().Be(100);
    }

    // ADR 0012 — the owner sees every lead; the sales manager only the team's; a salesperson only their own.
    [Fact]
    public async Task the_scope_decides_which_leads_each_role_reads()
    {
        var owner = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);
        var manager = await ApiTestOffice.SeedEmployeeAsync(factory, "Rina", Roles.SalesManager);
        var team = await ApiTestOffice.SeedEmployeeAsync(factory, "Karim", Roles.Salesperson, managerEmployeeId: manager.Id);
        var outsider = await ApiTestOffice.SeedEmployeeAsync(factory, "Salma", Roles.Salesperson);
        await ApiTestOffice.SeedLeadAsync(
            factory, "ScopeAll Team", team.Id, 10, new DateOnly(2027, 2, 1), Now);
        await ApiTestOffice.SeedLeadAsync(
            factory, "ScopeAll Outside", outsider.Id, 10, new DateOnly(2027, 2, 1), Now);

        var asOwner = await ListAsync("?search=ScopeAll", owner);
        var asManager = await ListAsync("?search=ScopeAll", manager);
        var asTeam = await ListAsync("?search=ScopeAll", team);
        var asOutsider = await ListAsync("?search=ScopeAll", outsider);

        asOwner.Total.Should().Be(2);
        asManager.Items.Should().ContainSingle().Which.CustomerName.Should().Be("ScopeAll Team");
        asTeam.Items.Should().ContainSingle().Which.CustomerName.Should().Be("ScopeAll Team");
        asOutsider.Items.Should().ContainSingle().Which.CustomerName.Should().Be("ScopeAll Outside");
    }

    // ADR 0025 — a bad id, stage or sort answers 422 naming the field.
    [Fact]
    public async Task a_bad_filter_answers_422_naming_each_bad_field()
    {
        var owner = await ApiTestOffice.SeedEmployeeAsync(factory, "Tareq", Roles.Owner);

        var badId = await ApiTestOffice.GetAsync(_client, "/leads?id=not-a-guid", owner);
        badId.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        (await badId.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Errors
            .Should().ContainSingle().Which.Should().BeEquivalentTo(new { Field = "id", Code = "out_of_range" });

        var emptyId = await ApiTestOffice.GetAsync(_client, $"/leads?id={Guid.Empty}", owner);
        emptyId.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

        var badStage = await ApiTestOffice.GetAsync(_client, "/leads?stage=closed", owner);
        badStage.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var stageError = (await badStage.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Errors
            .Should().ContainSingle().Which;
        stageError.Field.Should().Be("stage");
        stageError.Code.Should().Be("out_of_range");

        var badSort = await ApiTestOffice.GetAsync(_client, "/leads?sort=owner", owner);
        badSort.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        (await badSort.Content.ReadFromJsonAsync<ApiErrorResponse>())!.Errors
            .Should().ContainSingle().Which.Should().BeEquivalentTo(new { Field = "sort", Code = "out_of_range" });
    }

    // GR-012 / ADR 0013 — the operator is denied the route itself.
    [Fact]
    public async Task an_operator_listing_leads_gets_403_and_no_cookie_gets_401()
    {
        var operatorEmployee = await ApiTestOffice.SeedEmployeeAsync(factory, "Rahim", Roles.Operator);

        var forbidden = await ApiTestOffice.GetAsync(_client, "/leads", operatorEmployee);
        var anonymous = await ApiTestOffice.GetAsync(_client, "/leads", caller: null);

        forbidden.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        anonymous.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private async Task<PageResult<LeadResponse>> ListAsync(string query, Employee caller)
    {
        var response = await ApiTestOffice.GetAsync(_client, $"/leads{query}", caller);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return (await response.Content.ReadFromJsonAsync<PageResult<LeadResponse>>())!;
    }
}
