using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Auth;
using SutoliTees.Contracts;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leave;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// <c>POST /leave-requests</c>, <c>GET /leave-requests</c> and
/// <c>POST /leave-requests/{id}/approve</c> through the real application on SQLite.
/// </summary>
public sealed class RequestingAndApprovingLeaveTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private static readonly DateOnly Thursday = new(2027, 1, 14);
    private static readonly DateOnly Sunday = new(2027, 1, 10);

    private readonly HttpClient _client = factory.CreateClient();

    // AC10.1
    [Fact]
    public async Task a_request_is_stored_in_the_pending_state()
    {
        var person = await SeedEmployeeAsync(Roles.Salesperson);

        var response = await RequestAsync(person, Sunday, Thursday);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        (await response.Content.ReadFromJsonAsync<LeaveRequestResponse>()).Should().BeEquivalentTo(new
        {
            Status = LeaveStatus.Pending,
            WorkingDays = 5,
        });
    }

    // AC10.4
    [Fact]
    public async Task an_end_earlier_than_the_start_answers_422_naming_the_end_field()
    {
        var person = await SeedEmployeeAsync(Roles.Salesperson);

        var response = await RequestAsync(person, Thursday, Sunday);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        (await response.Content.ReadAsStringAsync()).Should().Contain("end");
    }

    // AC10.2
    [Fact]
    public async Task a_sales_manager_approves_a_pending_request()
    {
        var person = await SeedEmployeeAsync(Roles.Salesperson);
        var manager = await SeedEmployeeAsync(Roles.SalesManager);
        var request = await RequestAsync(person, Sunday, Thursday);
        var id = (await request.Content.ReadFromJsonAsync<LeaveRequestResponse>())!.Id;

        var response = await CallAsync(HttpMethod.Post, $"/leave-requests/{id}/approve", manager);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<LeaveRequestResponse>())!.Status.Should().Be(LeaveStatus.Approved);
    }

    // AC10.2 — GR-017: the owner approves too.
    [Fact]
    public async Task the_owner_approves_a_pending_request()
    {
        var person = await SeedEmployeeAsync(Roles.Salesperson);
        var owner = await SeedEmployeeAsync(Roles.Owner);
        var request = await RequestAsync(person, Sunday, Thursday);
        var id = (await request.Content.ReadFromJsonAsync<LeaveRequestResponse>())!.Id;

        var response = await CallAsync(HttpMethod.Post, $"/leave-requests/{id}/approve", owner);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    // AC10.2 — GR-017: a person may never approve their own request.
    [Fact]
    public async Task an_owner_approving_their_own_request_is_refused()
    {
        var owner = await SeedEmployeeAsync(Roles.Owner);
        var request = await RequestAsync(owner, Sunday, Thursday);
        var id = (await request.Content.ReadFromJsonAsync<LeaveRequestResponse>())!.Id;

        var response = await CallAsync(HttpMethod.Post, $"/leave-requests/{id}/approve", owner);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // AC10.6 — a role that may not approve sees the same answer as for a request that is not there.
    [Fact]
    public async Task a_salesperson_approving_someone_elses_request_gets_404()
    {
        var owner = await SeedEmployeeAsync(Roles.Salesperson);
        var someoneElse = await SeedEmployeeAsync(Roles.Salesperson);
        var request = await RequestAsync(owner, Sunday, Thursday);
        var id = (await request.Content.ReadFromJsonAsync<LeaveRequestResponse>())!.Id;

        var response = await CallAsync(HttpMethod.Post, $"/leave-requests/{id}/approve", someoneElse);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // AC10.6
    [Fact]
    public async Task a_missing_request_and_a_request_the_caller_may_not_see_answer_with_the_same_body()
    {
        var owner = await SeedEmployeeAsync(Roles.Salesperson);
        var someoneElse = await SeedEmployeeAsync(Roles.Salesperson);
        var request = await RequestAsync(owner, Sunday, Thursday);
        var id = (await request.Content.ReadFromJsonAsync<LeaveRequestResponse>())!.Id;

        var notYours = await CallAsync(HttpMethod.Post, $"/leave-requests/{id}/approve", someoneElse);
        var missing = await CallAsync(HttpMethod.Post, $"/leave-requests/{Guid.NewGuid()}/approve", someoneElse);

        notYours.StatusCode.Should().Be(missing.StatusCode);
        (await notYours.Content.ReadAsStringAsync()).Should().Be(await missing.Content.ReadAsStringAsync());
    }

    // AC10.3 — a pending request is listed for its owner and carries the pending state.
    [Fact]
    public async Task the_owner_lists_their_own_pending_request()
    {
        var person = await SeedEmployeeAsync(Roles.Salesperson);
        await RequestAsync(person, Sunday, Thursday);

        var page = await CallAsync(HttpMethod.Get, "/leave-requests", person);

        var body = await page.Content.ReadFromJsonAsync<PageResultResponse>();
        body!.Total.Should().Be(1);
        body.Items.Should().ContainSingle().Which.Status.Should().Be(LeaveStatus.Pending);
    }

    // MR-3 — a person sees only their own leave requests, so another person's request is not in the
    // list at all.
    [Fact]
    public async Task a_person_lists_only_their_own_requests()
    {
        var person = await SeedEmployeeAsync(Roles.Salesperson);
        var someoneElse = await SeedEmployeeAsync(Roles.Salesperson);
        await RequestAsync(person, Sunday, Thursday);
        await RequestAsync(someoneElse, Sunday, Thursday);

        var page = await CallAsync(HttpMethod.Get, "/leave-requests", person);

        var body = await page.Content.ReadFromJsonAsync<PageResultResponse>();
        body!.Total.Should().Be(1);
        body.Items.Should().ContainSingle().Which.EmployeeId.Should().Be(person.Id);
    }

    // GR-079 — the leave list is paged, so a page of one holds one request while the person holds
    // two. The order inside the page is not asserted: GR-079's two rulings disagree on the default
    // sort and no agent picks between them.
    [Fact]
    public async Task the_leave_list_returns_one_page_of_requests()
    {
        var person = await SeedEmployeeAsync(Roles.Salesperson);
        await RequestAsync(person, Sunday, Sunday);
        await RequestAsync(person, Thursday, Thursday);

        var page = await CallAsync(HttpMethod.Get, "/leave-requests?size=1", person);

        var body = await page.Content.ReadFromJsonAsync<PageResultResponse>();
        body!.Size.Should().Be(1);
        body.Items.Should().ContainSingle();
        body.Total.Should().Be(2);
    }

    private Task<HttpResponseMessage> RequestAsync(Employee person, DateOnly start, DateOnly end)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/leave-requests")
        {
            Content = JsonContent.Create(new CreateLeaveRequest(start, end)),
        };
        request.Headers.Add(CallerResolver.Header, person.Id.ToString());
        return _client.SendAsync(request);
    }

    private Task<HttpResponseMessage> CallAsync(HttpMethod method, string path, Employee person)
    {
        var request = new HttpRequestMessage(method, path);
        request.Headers.Add(CallerResolver.Header, person.Id.ToString());
        return _client.SendAsync(request);
    }

    private async Task<Employee> SeedEmployeeAsync(string role)
    {
        var employee = Employee.Create(
            "Leave Person",
            role,
            isSenior: false,
            login: $"leave-{Guid.NewGuid():N}");

        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<EmployeeRepository>().AddAsync(employee);
        return employee;
    }

    private sealed record PageResultResponse(
        IReadOnlyList<LeaveRequestResponse> Items,
        int Page,
        int Size,
        int Total);
}
