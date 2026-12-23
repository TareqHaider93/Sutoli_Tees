using SutoliTees.Domain.Customers;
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

    // Customers have no owner of their own: a person sees a customer through the leads they can
    // see (ruling 2026-12-23), so widening the lead rule widens this one with it.
    public static IQueryable<Customer> VisibleTo(this IQueryable<Customer> customers, IQueryable<Lead> leads, Caller caller)
    {
        var visibleLeads = leads.VisibleTo(caller);
        return customers.Where(c => visibleLeads.Any(l => l.CustomerId == c.Id));
    }
}
