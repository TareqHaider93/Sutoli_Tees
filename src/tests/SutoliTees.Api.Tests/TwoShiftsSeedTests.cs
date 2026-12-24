using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using SutoliTees.Data;
using SutoliTees.Data.Seed;
using SutoliTees.Domain.Shifts;
using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// The seed on a fresh database, in its own fixture so no other test's rows are present: exactly
/// the two shifts the brief names, and a repeated run adds nothing (AC13.1).
/// </summary>
public sealed class TwoShiftsSeedTests(SqliteApiFactory factory) : IClassFixture<SqliteApiFactory>
{
    // AC13.1
    [Fact]
    public async Task the_seed_stores_exactly_the_two_shifts()
    {
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<Seeder>();
            await seeder.SeedAsync();
            await seeder.SeedAsync();
        }

        await using var readScope = factory.Services.CreateAsyncScope();
        var db = readScope.ServiceProvider.GetRequiredService<SutoliTeesDbContext>();
        var shifts = await new ShiftRepository(db).ListAllAsync();

        shifts.Should().HaveCount(2);
        shifts.Select(s => s.Name).Should().Equal("10:00-16:00", "16:00-22:00");
    }
}
