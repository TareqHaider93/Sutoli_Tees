using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Data;

namespace SutoliTees.Api.Tests;

/// <summary>
/// The fast API fixture: the real application on a SQLite file that lives only as long as the
/// connection is open.
/// </summary>
/// <remarks>
/// <para>
/// Use it for CRUD, validation, and the 422 / 404 contracts — the cases where the database
/// engine's concurrency behaviour does not matter.
/// </para>
/// <para>
/// <b>Do not use it for the assignment lock or the per-minute job.</b> SQLite serialises
/// writes at the file level, so a concurrency test here passes whether or not the isolation
/// level is raised. Those tests belong to <see cref="SqlServerApiFactory"/>. See
/// <c>docs/adr/0010-serializable-assignment-lock.md</c>.
/// </para>
/// </remarks>
public sealed class SqliteApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"sutoli-tests-{Guid.NewGuid():N}";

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

            // A private in-memory SQLite database, shared by every connection in this factory so
            // the tests see the same rows. The name is unique per factory, so two fixtures
            // never see each other's data.
            services.AddDbContext<SutoliTeesDbContext>(options =>
                options.UseSqlite($"DataSource=file:{_databaseName}?mode=memory&cache=shared"));
        });
    }
}
