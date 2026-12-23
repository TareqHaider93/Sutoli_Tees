using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Auth;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Domain.Access;
using SutoliTees.Domain.Attendance;
using SutoliTees.Domain.Employees;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// <c>POST /attendance/check-in</c> and <c>POST /attendance/check-out</c> through the real
/// application on SQLite.
/// </summary>
public sealed class CheckingInAndOutTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    // AC12.1 — and AC12.7: GR-034 rules that no roster entry is required, and this person has none.
    [Fact]
    public async Task a_check_in_stores_an_attendance_record()
    {
        var person = await SeedEmployeeAsync();

        var response = await CallAsync(HttpMethod.Post, "/attendance/check-in", person);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        (await response.Content.ReadFromJsonAsync<AttendanceResponse>())!.CheckedOutAt.Should().BeNull();
    }

    // AC12.5
    [Fact]
    public async Task a_second_check_in_while_checked_in_answers_409_and_stores_nothing()
    {
        var person = await SeedEmployeeAsync();
        await CallAsync(HttpMethod.Post, "/attendance/check-in", person);

        var response = await CallAsync(HttpMethod.Post, "/attendance/check-in", person);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await CountAsync(person)).Should().Be(1);
    }

    // AC12.2
    [Fact]
    public async Task a_check_out_is_stored_on_the_same_record()
    {
        var person = await SeedEmployeeAsync();
        var checkIn = await CallAsync(HttpMethod.Post, "/attendance/check-in", person);
        var id = (await checkIn.Content.ReadFromJsonAsync<AttendanceResponse>())!.Id;

        var response = await CallAsync(HttpMethod.Post, "/attendance/check-out", person);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<AttendanceResponse>();
        body!.Id.Should().Be(id);
        body.CheckedOutAt.Should().NotBeNull();
    }

    // AC12.3
    [Fact]
    public async Task a_person_who_has_checked_out_can_check_in_again()
    {
        var person = await SeedEmployeeAsync();
        await CallAsync(HttpMethod.Post, "/attendance/check-in", person);
        await CallAsync(HttpMethod.Post, "/attendance/check-out", person);

        var response = await CallAsync(HttpMethod.Post, "/attendance/check-in", person);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        (await CountAsync(person)).Should().Be(2);
    }

    // AC12.4
    [Fact]
    public async Task a_check_out_with_no_open_check_in_is_refused()
    {
        var person = await SeedEmployeeAsync();

        var response = await CallAsync(HttpMethod.Post, "/attendance/check-out", person);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    // AC12.6
    [Fact]
    public async Task a_caller_we_do_not_know_answers_404_rather_than_creating_a_record()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/attendance/check-in");
        request.Headers.Add(CallerResolver.Header, Guid.NewGuid().ToString());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private Task<HttpResponseMessage> CallAsync(HttpMethod method, string path, Employee person)
    {
        var request = new HttpRequestMessage(method, path);
        request.Headers.Add(CallerResolver.Header, person.Id.ToString());
        return _client.SendAsync(request);
    }

    private async Task<Employee> SeedEmployeeAsync()
    {
        var employee = Employee.Create(
            "Attendance Person",
            Roles.Salesperson,
            isSenior: false,
            login: $"attendance-{Guid.NewGuid():N}");

        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<EmployeeRepository>().AddAsync(employee);
        return employee;
    }

    private async Task<int> CountAsync(Employee person)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        return await db.Set<AttendanceRecord>().CountAsync(a => a.EmployeeId == person.Id);
    }
}
