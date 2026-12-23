using SutoliTees.Domain.Leads;

namespace SutoliTees.Domain.Access;

/// <summary>
/// The only implementation of the scope rule (ADR 0003), applied inside the query so a record
/// outside scope is never loaded.
/// </summary>
public static class ScopeQueries
{
    // Every role sees only its own records until GR-013 (the owner role) and GR-014 (a manager's
    // team) are ruled: a missing ruling hides records rather than exposing them.
    public static IQueryable<Lead> VisibleTo(this IQueryable<Lead> leads, Caller caller) =>
        leads.Where(l => l.OwnerEmployeeId == caller.EmployeeId);
}
