using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Auth;
using SutoliTees.Common;
using SutoliTees.Contracts;
using SutoliTees.Data;
using SutoliTees.Domain.Employees;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// ADR 0026: <c>POST /auth/logout</c> clears the sign-in cookie and <c>GET /auth/me</c> answers who
/// the cookie names. Both are exercised through the real application on SQLite. The client stores
/// no cookies, so every request carries exactly the cookie the test gives it.
/// </summary>
public sealed class SigningOutAndReadingTheCallerTests(SqliteApiFactory factory)
    : IClassFixture<SqliteApiFactory>
{
    private static readonly JsonSerializerOptions WebJson = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _client = factory.CreateClient(
        new WebApplicationFactoryClientOptions { HandleCookies = false });

    private const string Password = "Sutoli-Tees1!";

    [Fact]
    public async Task sign_out_clears_the_cookie_and_the_next_call_without_it_answers_401()
    {
        var employee = await SeedEmployeeAsync("Karim", Roles.Salesperson);
        var cookie = await LoginCookieAsync(employee);

        var signedOut = await SendAsync(HttpMethod.Post, "/auth/logout", cookie);

        signedOut.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var setCookie = signedOut.Headers.GetValues("Set-Cookie").Should().ContainSingle().Which;
        setCookie.Should().StartWith($"{AuthCookie.Name}=");
        setCookie.Should().ContainEquivalentOf("httponly");
        setCookie.Should().ContainEquivalentOf("samesite=strict");
        setCookie.Should().ContainEquivalentOf("path=/");
        setCookie.Should().Contain("expires=Thu, 01 Jan 1970");

        // The cookie is gone, so the browser sends none: the same route now answers 401.
        var afterwards = await SendAsync(HttpMethod.Get, "/auth/me", cookie: null);

        afterwards.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var error = JsonSerializer.Deserialize<ApiErrorResponse>(
            await afterwards.Content.ReadAsStringAsync(), WebJson)!.Errors.Should().ContainSingle().Which;
        error.Field.Should().Be("authorization");
        error.Code.Should().Be("unauthenticated");
    }

    [Fact]
    public async Task sign_out_answers_the_same_when_nobody_is_signed_in()
    {
        var signedOut = await SendAsync(HttpMethod.Post, "/auth/logout", cookie: null);

        signedOut.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task me_answers_who_the_cookie_names_and_nothing_else()
    {
        foreach (var role in Roles.All)
        {
            var employee = await SeedEmployeeAsync("Salma", role);
            var cookie = await LoginCookieAsync(employee);

            var me = await SendAsync(HttpMethod.Get, "/auth/me", cookie);

            me.StatusCode.Should().Be(HttpStatusCode.OK);
            (await me.Content.ReadFromJsonAsync<LoginResponse>()).Should()
                .BeEquivalentTo(new LoginResponse(employee.Id, employee.Name, employee.Role));

            // No token, no email and no password in the body (ADR 0023; SRS-096).
            var body = await me.Content.ReadAsStringAsync();
            body.Should().NotContain(employee.Login);
            body.Should().NotContain(Password);
            body.Should().NotContain("eyJ");
        }
    }

    [Fact]
    public async Task me_answers_401_with_the_same_body_as_any_other_route_without_a_credential()
    {
        var noCookie = await SendAsync(HttpMethod.Get, "/auth/me", cookie: null);
        var forgedCookie = await SendAsync(
            HttpMethod.Get, "/auth/me", $"{AuthCookie.Name}=not-a-token");

        noCookie.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        forgedCookie.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await forgedCookie.Content.ReadAsStringAsync())
            .Should().Be(await noCookie.Content.ReadAsStringAsync());
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method, string path, string? cookie)
    {
        var request = new HttpRequestMessage(method, path);
        if (cookie is not null)
        {
            request.Headers.Add("Cookie", cookie);
        }

        return await _client.SendAsync(request);
    }

    private async Task<string> LoginCookieAsync(Employee employee)
    {
        var response = await _client.PostAsJsonAsync(
            "/auth/login", new LoginRequest(employee.Login, Password));
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return response.Headers.GetValues("Set-Cookie").Single().Split(';')[0];
    }

    private async Task<Employee> SeedEmployeeAsync(string name, string role)
    {
        var email = $"{name.ToLowerInvariant()}-{Guid.NewGuid():N}@sutolitees.test";
        var employee = Employee.Create(name, role, isSenior: false, login: email);
        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<EmployeeRepository>().AddAsync(employee);

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser { UserName = email, Email = email, EmployeeId = employee.Id };
        (await users.CreateAsync(user, Password)).Succeeded.Should().BeTrue();
        return employee;
    }
}
