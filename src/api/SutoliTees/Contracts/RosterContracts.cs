using SutoliTees.Domain.Roster;

namespace SutoliTees.Contracts;

/// <summary>
/// The body of <c>POST /roster-entries</c>. Read as strings so a malformed value answers 422 naming
/// the field rather than a model-binding 400.
/// </summary>
public sealed record CreateRosterEntry(string? EmployeeId, string? Day, string? ShiftId);

public sealed record RosterEntryResponse(Guid Id, Guid EmployeeId, DateOnly Day, Guid ShiftId)
{
    public static RosterEntryResponse From(RosterEntry entry) => new(entry.Id, entry.EmployeeId, entry.Day, entry.ShiftId);
}

/// <summary>
/// The week read: the Monday asked for (yyyy-MM-dd) and the entries in scope. Page fields are those
/// of the shared <c>PageQuery</c>/<c>PageResult</c>.
/// </summary>
public sealed record RosterWeekResponse(
    DateOnly Week,
    int Page,
    int Size,
    int Total,
    IReadOnlyList<RosterEntryResponse> Entries);
