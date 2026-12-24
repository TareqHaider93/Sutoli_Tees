namespace SutoliTees.Domain.Roster;

/// <summary>A roster entry with the person's name, as the week read answers it (ADR 0025).</summary>
public sealed record RosterEntryWithName(DateOnly Day, Guid EmployeeId, string EmployeeName, Guid ShiftId);
