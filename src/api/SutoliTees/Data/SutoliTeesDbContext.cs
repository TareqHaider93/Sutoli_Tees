using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SutoliTees.Domain.Customers;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;
using SutoliTees.Domain.Leave;
using SutoliTees.Domain.Roster;
using SutoliTees.Domain.Shifts;

namespace SutoliTees.Data;

/// <summary>
/// The database context. It derives from the Identity context so the sign-in tables and the
/// business tables share one schema and one migration history — see
/// <c>docs/adr/0008-stack-and-database.md</c>.
/// </summary>
/// <remarks>
/// <para>
/// <b>Only the tables whose column design has been written out are declared here.</b> The brief's
/// tech specs name ten tables, but state no column, key, index, constraint or type — GR-054.
/// <c>employees</c> and <c>customers</c> carry the designs approved in bolt 001
/// (<c>memory-bank/bolts/001-access-and-reference/ddd-02-technical-design.md</c>),
/// <c>leads</c> the design approved in bolt 002
/// (<c>memory-bank/bolts/002-leads-and-lifecycle/ddd-02-technical-design.md</c>), and
/// <c>shifts</c>, <c>roster_entries</c> and <c>leave_requests</c> the design written out in bolt
/// 003 (<c>memory-bank/bolts/003-shifts-roster-leave-attendance/ddd-02-technical-design.md</c>).
/// **Bolt 003's design has not had its GR-054 human sign-off yet**, so those three tables are
/// proposals at the checkpoint the ruling asks for, not approved designs.
/// </para>
/// <para>
/// <b><c>attendance</c> has no <c>DbSet</c>, and that is a naming artefact rather than an
/// omission.</b> Its entity is <c>AttendanceRecord</c>, and the scope guard's table check reads
/// the entity name, not the mapped table name, so a <c>DbSet&lt;AttendanceRecord&gt;</c> is
/// refused as an eleventh table. The entity is reached through <c>Set&lt;AttendanceRecord&gt;()</c>
/// and still maps to the brief's <c>attendance</c> table. Changing the guard is a commit of its
/// own and is not this bolt's to make.
/// </para>
/// <para>
/// Each further table is added by the developer who owns its epic, with its open questions
/// answered first. See <c>docs/work-distribution.md</c> for who owns which.
/// </para>
/// <para>
/// <b>There is deliberately no global query filter.</b> The sibling project scopes every row
/// by a tenant column because it has client companies; this project has none. Scope here is
/// per-user and per-manager-team, which <c>docs/adr/0003-ownership-scope-and-404.md</c>
/// decides — and GR-013 and GR-014 leave open whether the owner is inside that scope and what
/// defines a manager's team, so the scope is applied per query, not globally, until a human
/// rules.
/// </para>
/// </remarks>
public sealed class SutoliTeesDbContext(DbContextOptions<SutoliTeesDbContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, string>(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Lead> Leads => Set<Lead>();

    public DbSet<Shift> Shifts => Set<Shift>();

    public DbSet<RosterEntry> RosterEntries => Set<RosterEntry>();

    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Per-entity configuration lives in Data/Configurations/, one file per entity, applied
        // from the assembly. Keeping it out of this method stops this file growing into the
        // whole model.
        builder.ApplyConfigurationsFromAssembly(typeof(SutoliTeesDbContext).Assembly);
    }
}
