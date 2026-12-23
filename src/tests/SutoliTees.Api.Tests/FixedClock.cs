using SutoliTees.Common;

namespace SutoliTees.Api.Tests;

/// <summary>
/// The test clock: time stands still until a test moves it, so a rule that reads "now" is proven
/// at an exact instant rather than against the wall clock (ADR 0002, <c>Common/Clock.cs</c>).
/// </summary>
public sealed class FixedClock : IClock
{
    public DateTimeOffset UtcNow { get; set; } = DateTimeOffset.UnixEpoch;

    /// <summary>Pins the clock to the given instant for the rest of the test.</summary>
    public void Set(DateTimeOffset now) => UtcNow = now;
}
