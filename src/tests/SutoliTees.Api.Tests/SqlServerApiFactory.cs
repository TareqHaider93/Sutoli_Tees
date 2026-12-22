using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Data;

namespace SutoliTees.Api.Tests;

/// <summary>
/// The concurrency fixture: the real application against real SQL Server.
/// </summary>
/// <remarks>
/// <para>
/// <b>This is the only fixture allowed to prove the assignment lock.</b> The lock is a
/// <c>SERIALIZABLE</c> transaction — <c>docs/adr/0010-serializable-assignment-lock.md</c> — and
/// SQLite serialises writes at the file level, so on SQLite a test would pass even with the
/// isolation level dropped to the default. A test that cannot fail is not a test.
/// </para>
/// <para>
/// It needs <c>ConnectionStrings__Sutoli</c>, which the compose <c>test</c> service supplies.
/// Without it the fixture reports that it is unavailable and the tests that need it skip
/// rather than pass for the wrong reason.
/// </para>
/// </remarks>
public sealed class SqlServerApiFactory : WebApplicationFactory<Program>
{
    /// <summary>
    /// Whether a SQL Server connection string is configured. A test that needs real SQL Server
    /// must assert on this and skip when it is false — silently falling back to SQLite would
    /// turn the lock's proof into a no-op.
    /// </summary>
    public static bool IsAvailable =>
        !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ConnectionStrings__Sutoli"));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<SutoliTeesDbContext>));

            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Sutoli")
                ?? throw new InvalidOperationException(
                    "ConnectionStrings__Sutoli is not set. The assignment-lock tests need real SQL Server; "
                    + "run them through `make test-api` so the compose db service supplies it.");

            services.AddDbContext<SutoliTeesDbContext>(options => options.UseSqlServer(connectionString));
        });
    }
}
