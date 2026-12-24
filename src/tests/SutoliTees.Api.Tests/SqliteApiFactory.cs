using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SutoliTees.Common;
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
    /// <summary>
    /// The clock the application reads. A test moves time with <see cref="FixedClock.Set"/>; it
    /// never reads the wall clock (ADR 0002).
    /// </summary>
    public FixedClock Clock { get; } = new();

    private readonly string _databaseName = $"sutoli-tests-{Guid.NewGuid():N}";

    // A shared in-memory SQLite database is dropped when its last connection closes, and the
    // application opens and closes one per query. This one stays open for the factory's life.
    private SqliteConnection? _keepAlive;

    private string ConnectionString => $"DataSource=file:{_databaseName}?mode=memory&cache=shared";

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
                options.UseSqlite(ConnectionString));

            // The injected clock (Common/Clock.cs) is replaced by a fixed one so a rule that
            // reads "now" is provable at an exact instant.
            var clockDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IClock));
            if (clockDescriptor is not null)
            {
                services.Remove(clockDescriptor);
            }

            services.AddSingleton<IClock>(Clock);

            // A token is issued at the injected clock (JwtTokenService reads IClock), but the JWT
            // bearer handler checks its lifetime against the wall clock: IdentityModel 8.19 keeps
            // TokenValidationParameters.TimeProvider internal, so no public setting reaches it.
            // A token issued at this fixture's pinned instant (UnixEpoch until a test moves the
            // clock) would therefore be "expired" and every signed-in call would answer 401.
            // Point lifetime validation at the same clock the application reads — in production
            // IClock is the system clock, so this is the same rule, not a weaker one.
            services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.TokenValidationParameters.LifetimeValidator = (notBefore, expires, _, parameters) =>
                {
                    if (!parameters.ValidateLifetime)
                    {
                        return true;
                    }

                    if (!expires.HasValue && parameters.RequireExpirationTime)
                    {
                        return false;
                    }

                    if (notBefore.HasValue && expires.HasValue && notBefore.Value > expires.Value)
                    {
                        return false;
                    }

                    var now = Clock.UtcNow.UtcDateTime;
                    if (notBefore.HasValue && notBefore.Value > now + parameters.ClockSkew)
                    {
                        return false;
                    }

                    if (expires.HasValue && expires.Value < now - parameters.ClockSkew)
                    {
                        return false;
                    }

                    return true;
                };
            });
        });
    }

    // The Testing environment applies no migration, so the schema is created from the model.
    protected override IHost CreateHost(IHostBuilder builder)
    {
        _keepAlive = new SqliteConnection(ConnectionString);
        _keepAlive.Open();

        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>().Database.EnsureCreated();
        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _keepAlive?.Dispose();
        }
    }
}
