using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SutoliTees.Data;

/// <summary>
/// Lets <c>dotnet ef</c> build a context without starting the application, so
/// <c>make migrate</c> works in a container with no database reachable at design time.
/// </summary>
/// <remarks>
/// Excluded from the coverage report: it only runs under <c>dotnet ef</c> and is never on a
/// request path.
/// </remarks>
public sealed class SutoliTeesDbContextFactory : IDesignTimeDbContextFactory<SutoliTeesDbContext>
{
    public SutoliTeesDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__Sutoli")
            ?? throw new InvalidOperationException(
                "ConnectionStrings__Sutoli is not set. Export it before running 'dotnet ef'; "
                + "docker-compose.yml supplies it for the container, and .env.example documents it "
                + "for the host.");

        var options = new DbContextOptionsBuilder<SutoliTeesDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new SutoliTeesDbContext(options);
    }
}
