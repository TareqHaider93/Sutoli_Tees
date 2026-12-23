using Microsoft.EntityFrameworkCore;
using SutoliTees.Data;

namespace SutoliTees.Api.Tests;

/// <summary>
/// The real SQL Server schema, built by the committed migrations rather than from the model, so a
/// test proves the column types the migration actually creates.
/// </summary>
public static class SqlServerDatabase
{
    public static string? SkipReason => SqlServerApiFactory.IsAvailable
        ? null
        : "Needs SQL Server: set ConnectionStrings__Sutoli, or run in CI or `make test-api`.";

    public static async Task MigrateIfAvailableAsync()
    {
        if (SqlServerApiFactory.IsAvailable)
        {
            await using var db = NewContext();
            await db.Database.MigrateAsync();
        }
    }

    public static SutoliTeesDbContext NewContext() =>
        new(new DbContextOptionsBuilder<SutoliTeesDbContext>()
            .UseSqlServer(Environment.GetEnvironmentVariable("ConnectionStrings__Sutoli"))
            .Options);
}
