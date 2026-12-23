using Xunit;

namespace SutoliTees.Api.Tests;

/// <summary>The theory form of <see cref="SqlServerFactAttribute"/>.</summary>
public sealed class SqlServerTheoryAttribute : TheoryAttribute
{
    public SqlServerTheoryAttribute() => Skip = SqlServerDatabase.SkipReason;
}
