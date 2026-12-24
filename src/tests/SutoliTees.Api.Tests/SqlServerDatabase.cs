using Microsoft.EntityFrameworkCore;
using SutoliTees.Data;

namespace SutoliTees.Api.Tests;

/// <summary>
/// The real SQL Server schema, built by the committed migrations rather than from the model, so a
/// test proves the column types the migration actually creates.
/// </summary>
public static class SqlServerDatabase
{
    // xUnit runs test collections in parallel, and each of the four SQL Server classes calls
    // MigrateIfAvailableAsync from its own IAsyncLifetime. Two concurrent first migrations both
    // decide the database is absent and both issue CREATE DATABASE, and the loser fails with
    // "Database 'SutoliTees' already exists". One migration per process removes the race, and
    // the migration itself is the only thing that has to happen once.
    private static readonly SemaphoreSlim MigrationGate = new(1, 1);

    public static string? SkipReason => SqlServerApiFactory.IsAvailable
        ? null
        : "Needs SQL Server: set ConnectionStrings__Sutoli, or run in CI or `make test-api`.";

    public static async Task MigrateIfAvailableAsync()
    {
        if (SqlServerApiFactory.IsAvailable)
        {
            await MigrationGate.WaitAsync();

            try
            {
                await using var db = NewContext();
                await db.Database.MigrateAsync();
            }
            finally
            {
                MigrationGate.Release();
            }
        }
    }

    public static SutoliTeesDbContext NewContext() =>
        new(new DbContextOptionsBuilder<SutoliTeesDbContext>()
            .UseSqlServer(Environment.GetEnvironmentVariable("ConnectionStrings__Sutoli"))
            .Options);
}
