using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>
/// A test that only SQL Server can prove. It is reported as skipped, never as passed, when
/// <c>ConnectionStrings__Sutoli</c> is unset, so a green run without a database is visibly
/// incomplete rather than silently wrong.
/// </summary>
public sealed class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute()
    {
        if (!SqlServerApiFactory.IsAvailable)
        {
            Skip = "Needs SQL Server: set ConnectionStrings__Sutoli, or run in CI or `make test-api`.";
        }
    }
}
