using System.Net;
using FluentAssertions;
using SharpYaml.Serialization;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// instructions.md §Build item 1: the back end commits its OpenAPI file, matching every
/// endpoint the code has. The file is generated from the running application, so this test
/// fails the build when the committed document and the code drift apart.
/// </summary>
public sealed class OpenApiDocumentTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static string CommittedDocumentPath()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "docs", "api", "openapi.yaml");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException(
            "docs/api/openapi.yaml is not present. The test image copies it in; regenerate it with `make openapi`.");
    }

    [Fact]
    public async Task the_running_app_serves_its_api_docs()
    {
        // §Build item 2: serve the API docs from the running app, not only commit them.
        var response = await _client.GetAsync("/swagger/v1/swagger.json");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task the_committed_document_matches_the_generated_one()
    {
        var generated = await _client.GetStringAsync("/swagger/v1/swagger.json");
        var committed = await File.ReadAllTextAsync(CommittedDocumentPath());

        // Compare the parsed documents, not the raw text: key order and whitespace are not part
        // of the contract, the paths and schemas are.
        var serializer = new Serializer();
        var generatedDoc = serializer.Deserialize<Dictionary<string, object>>(generated);
        var committedDoc = serializer.Deserialize<Dictionary<string, object>>(committed);

        generatedDoc.Should().NotBeNull();
        committedDoc.Should().NotBeNull();

        generatedDoc!.Keys.Should().BeEquivalentTo(committedDoc!.Keys);

        // The paths are what a consumer binds to. If they differ, the committed file is stale.
        generatedDoc["paths"].Should().BeEquivalentTo(committedDoc["paths"]);
    }
}
