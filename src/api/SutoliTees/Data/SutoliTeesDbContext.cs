using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SutoliTees.Domain.Attendance;
using SutoliTees.Domain.Customers;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leave;
using SutoliTees.Domain.Leads;
using SutoliTees.Domain.Notifications;
using SutoliTees.Domain.Roster;
using SutoliTees.Domain.Shifts;
using SutoliTees.Domain.Targets;

namespace SutoliTees.Data;

/// <summary>
/// The database context. It derives from the Identity context so the sign-in tables and the
/// business tables share one schema and one migration history — see
/// <c>docs/adr/0008-stack-and-database.md</c>.
/// </summary>
/// <remarks>
/// <para>
/// <b>Only the tables whose column design has been approved are declared here.</b> The brief's
/// tech specs name ten tables, but state no column, key, index, constraint or type — GR-054.
/// <c>employees</c> and <c>customers</c> carry the designs approved in bolt 001
/// (<c>memory-bank/bolts/001-access-and-reference/ddd-02-technical-design.md</c>), and
/// <c>leads</c> the design approved in bolt 002
/// (<c>memory-bank/bolts/002-leads-and-lifecycle/ddd-02-technical-design.md</c>).
/// </para>
/// <para>
/// Each further table is added by the developer who owns its epic, with its open questions
/// answered first. See <c>docs/work-distribution.md</c> for who owns which.
/// </para>
/// <para>
/// <b>There is deliberately no global query filter.</b> The sibling project scopes every row
/// by a tenant column because it has client companies; this project has none. Scope here is
/// per-user and per-manager-team, which <c>docs/adr/0003-ownership-scope-and-404.md</c> decides and
/// <c>docs/adr/0012-ownership-scope-owner-and-team.md</c> rules (the owner sees every record; a
/// manager's team is the <c>manager</c> column on <c>employees</c>). It is applied per query in
/// <c>Domain/Access/ScopeQueries.cs</c>, not globally.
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

    public DbSet<Attendance> Attendance => Set<Attendance>();

    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<Target> Targets => Set<Target>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Per-entity configuration lives in Data/Configurations/, one file per entity, applied
        // from the assembly. Keeping it out of this method stops this file growing into the
        // whole model.
        builder.ApplyConfigurationsFromAssembly(typeof(SutoliTeesDbContext).Assembly);

        // ADR 0025: targets.month is yyyy-MM. SQL Server checks it with LIKE; SQLite's LIKE has no
        // bracket classes, so the test provider reads the same shape with GLOB.
        var monthCheck = Database.IsSqlServer()
            ? "month LIKE '[0-9][0-9][0-9][0-9]-[0-9][0-9]'"
            : "month GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]'";
        builder.Entity<Target>().ToTable("targets", table => table.HasCheckConstraint("ck_targets_month", monthCheck));

        if (!Database.IsSqlServer())
        {
            StoreInstantsAsUtcDateTime(builder);
        }
    }

    /// <summary>
    /// SQLite stores a <see cref="DateTimeOffset"/> as text and can neither order nor compare it, so
    /// every query that sorts by an instant or filters on a window fails on the test provider while
    /// working on SQL Server. Storing the UTC instant as a <see cref="DateTime"/> gives SQLite a
    /// value it can do both with, and it is the same instant the column holds on SQL Server.
    /// </summary>
    /// <remarks>
    /// Applied to the SQLite test provider only. SQL Server keeps <c>datetimeoffset</c>, so no
    /// migration and no production column type changes.
    /// </remarks>
    private static void StoreInstantsAsUtcDateTime(ModelBuilder builder)
    {
        var converter = new ValueConverter<DateTimeOffset, DateTime>(
            instant => instant.UtcDateTime,
            stored => new DateTimeOffset(DateTime.SpecifyKind(stored, DateTimeKind.Utc)));

        var nullableConverter = new ValueConverter<DateTimeOffset?, DateTime?>(
            instant => instant.HasValue ? instant.Value.UtcDateTime : null,
            stored => stored.HasValue
                ? new DateTimeOffset(DateTime.SpecifyKind(stored.Value, DateTimeKind.Utc))
                : null);

        foreach (var property in builder.Model.GetEntityTypes().SelectMany(entity => entity.GetProperties()))
        {
            if (property.ClrType == typeof(DateTimeOffset))
            {
                property.SetValueConverter(converter);
            }
            else if (property.ClrType == typeof(DateTimeOffset?))
            {
                property.SetValueConverter(nullableConverter);
            }
        }
    }
}
