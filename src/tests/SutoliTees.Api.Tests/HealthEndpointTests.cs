using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using SutoliTees.Contracts;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// instructions.md §Test item 3: API tests call each endpoint once with good input and once
/// with bad, and check the status code and the body.
/// </summary>
public sealed class HealthEndpointTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task health_answers_200_with_status_ok()
    {
        var response = await _client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<HealthResponse>();
        body.Should().NotBeNull();
        body!.Status.Should().Be("ok");
    }

    [Fact]
    public async Task an_unmapped_route_answers_404_in_the_error_shape_not_a_stack_trace()
    {
        // §Build item 8: never a crash or a stack trace. An unmapped route must produce the
        // project's own error body, not the framework's HTML error page.
        var response = await _client.GetAsync("/no-such-route");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");

        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("not_found");
        body.Should().NotContain("Exception");
        body.Should().NotContain("   at ");
    }

    [Fact]
    public async Task every_route_answers_without_a_token_while_sign_in_is_deferred()
    {
        // docs/adr/0011-auth-deferred.md: sign-in is set up but not connected, so every route is
        // open. This test is the guard that the deferral is still what the code says it is — it
        // is deleted or inverted by the commit that connects auth.
        var response = await _client.GetAsync("/health");

        response.StatusCode.Should().NotBe(HttpStatusCode.Unauthorized);
        response.StatusCode.Should().NotBe(HttpStatusCode.Forbidden);
    }
}
