namespace SutoliTees.Contracts;

/// <summary>
/// The body of <c>POST /roster-entries</c> — the screen's <c>NewRosterEntry</c> (ADR 0025): the
/// field is <c>date</c>, not <c>day</c>. Read as strings so a malformed value answers 422 naming
/// the field rather than a model-binding 400.
/// </summary>
public sealed record CreateRosterEntry(string? EmployeeId, string? Date, string? ShiftId);

public sealed record ShiftResponse(Guid Id, string StartsAt, string EndsAt);

public sealed record RosterEntryResponse(Guid EmployeeId, string EmployeeName, Guid ShiftId);

public sealed record RosterDayResponse(DateOnly Date, IReadOnlyList<RosterEntryResponse> Entries);

/// <summary>
/// The week read (ADR 0025): the two shifts with their Dhaka times and every day of the requested
/// Monday–Sunday week in order (empty entries kept). Not paged.
/// </summary>
public sealed record RosterWeekResponse(
    IReadOnlyList<ShiftResponse> Shifts,
    IReadOnlyList<RosterDayResponse> Days);
