namespace SutoliTees.Domain.Shifts;

/// <summary>
/// One of the two shifts (AC13.1). ADR 0016 GR-027: a shift is a UTC instant — 10:00-16:00 Dhaka is
/// 04:00-10:00 UTC and 16:00-22:00 Dhaka is 10:00-16:00 UTC. Exactly two exist; no third is added.
/// </summary>
public sealed class Shift
{
    // The length of the longer of the two names the brief gives: "10:00-16:00".
    public const int NameMaxLength = 11;

    public static readonly IReadOnlyList<string> Names = ["10:00-16:00", "16:00-22:00"];

    private Shift(Guid id, string name, DateTimeOffset startAt, DateTimeOffset endAt)
    {
        Id = id;
        Name = name;
        StartAt = startAt.ToUniversalTime();
        EndAt = endAt.ToUniversalTime();
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public DateTimeOffset StartAt { get; private set; }

    public DateTimeOffset EndAt { get; private set; }

    public static Shift Define(Guid id, string name, DateTimeOffset startAt, DateTimeOffset endAt) =>
        new(id, name, startAt, endAt);

    /// <summary>
    /// This shift's UTC interval on a Dhaka calendar date: the stored UTC time-of-day placed on
    /// that date. 10:00–16:00 Dhaka on day D is 04:00–10:00 UTC on the same UTC date D; 16:00–22:00
    /// Dhaka is 10:00–16:00 UTC (ADR 0016 GR-027).
    /// </summary>
    public (DateTimeOffset Start, DateTimeOffset End) IntervalOn(DateOnly dhakaDay) =>
        (At(dhakaDay, StartAt), At(dhakaDay, EndAt));

    /// <summary>The half-open interval check (bolt 003's proposal until the 16:00 boundary is ruled): start &lt;= now &lt; end.</summary>
    public bool RunsAt(DateOnly dhakaDay, DateTimeOffset nowUtc)
    {
        var (start, end) = IntervalOn(dhakaDay);
        var now = nowUtc.ToUniversalTime();
        return start <= now && now < end;
    }

    private static DateTimeOffset At(DateOnly dhakaDay, DateTimeOffset utcShiftInstant) =>
        new DateTimeOffset(
            dhakaDay.ToDateTime(TimeOnly.FromDateTime(utcShiftInstant.UtcDateTime)),
            TimeSpan.Zero);
}
