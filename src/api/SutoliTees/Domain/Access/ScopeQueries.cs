using SutoliTees.Auth;
using SutoliTees.Domain.Customers;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leave;
using SutoliTees.Domain.Leads;
using SutoliTees.Domain.Roster;

namespace SutoliTees.Domain.Access;

/// <summary>
/// The only implementation of the scope rule (ADR 0003, ADR 0012), applied inside the query so a
/// record outside scope is never loaded. A record outside scope is the same <c>null</c> as a record
/// that does not exist, so both answer 404 (ADR 0018, GR-015).
/// </summary>
public static class ScopeQueries
{
    // ADR 0012 (2026-12-23, closes GR-013 and GR-014): three branches.
    // - The owner is outside the ownership scope and sees every record.
    // - A sales manager sees their team's records: every employee whose nullable manager column
    //   names that manager (ADR 0012). An employee with no manager is in no team.
    // - Everyone else sees only their own records (ADR 0003).
    public static IQueryable<Lead> VisibleTo(
        this IQueryable<Lead> leads,
        IQueryable<Employee> employees,
        Caller caller) =>
        caller.Role switch
        {
            Roles.Owner => leads,
            Roles.SalesManager => leads.Where(l =>
                employees.Any(e => e.Id == l.OwnerEmployeeId && e.ManagerEmployeeId == caller.EmployeeId)),
            _ => leads.Where(l => l.OwnerEmployeeId == caller.EmployeeId),
        };

    // Customers have no owner of their own: a person sees a customer through the leads they can
    // see (ruling 2026-12-23), so the same three branches (ADR 0012) widen this one with it.
    public static IQueryable<Customer> VisibleTo(
        this IQueryable<Customer> customers,
        IQueryable<Lead> leads,
        IQueryable<Employee> employees,
        Caller caller)
    {
        var visibleLeads = leads.VisibleTo(employees, caller);
        return customers.Where(c => visibleLeads.Any(l => l.CustomerId == c.Id));
    }

    // Bolt 003's two records are scoped by the employee they belong to. The same three branches:
    // owner all; sales manager their team through employees.manager; everyone else their own.
    public static IQueryable<LeaveRequest> VisibleTo(
        this IQueryable<LeaveRequest> requests,
        IQueryable<Employee> employees,
        Caller caller) =>
        caller.Role switch
        {
            Roles.Owner => requests,
            Roles.SalesManager => requests.Where(r =>
                employees.Any(e => e.Id == r.EmployeeId && e.ManagerEmployeeId == caller.EmployeeId)),
            _ => requests.Where(r => r.EmployeeId == caller.EmployeeId),
        };

    // Bolt 005's report rows: the salespeople the caller may see — owner all; a sales manager
    // their team through employees.manager; everyone else themselves.
    public static IQueryable<Employee> VisibleTo(this IQueryable<Employee> employees, Caller caller) =>
        caller.Role switch
        {
            Roles.Owner => employees,
            Roles.SalesManager => employees.Where(e => e.ManagerEmployeeId == caller.EmployeeId),
            _ => employees.Where(e => e.Id == caller.EmployeeId),
        };

    public static IQueryable<RosterEntry> VisibleTo(
        this IQueryable<RosterEntry> entries,
        IQueryable<Employee> employees,
        Caller caller) =>
        caller.Role switch
        {
            Roles.Owner => entries,
            Roles.SalesManager => entries.Where(r =>
                employees.Any(e => e.Id == r.EmployeeId && e.ManagerEmployeeId == caller.EmployeeId)),
            _ => entries.Where(r => r.EmployeeId == caller.EmployeeId),
        };
}
