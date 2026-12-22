using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SutoliTees.Data;

/// <summary>
/// The database context. It derives from the Identity context so the sign-in tables and the
/// business tables share one schema and one migration history — see
/// <c>docs/adr/0008-stack-and-database.md</c>.
/// </summary>
/// <remarks>
/// <para>
/// <b>No table is declared here yet.</b> The brief's tech specs name ten tables —
/// <c>customers</c>, <c>leads</c>, <c>lead_owner_history</c>, <c>employees</c>, <c>shifts</c>,
/// <c>roster_entries</c>, <c>leave_requests</c>, <c>attendance</c>, <c>targets</c>,
/// <c>notifications</c> — but no column, key, index, constraint or type is stated anywhere,
/// and <c>aidlc-docs/inception/application-design/erd.md</c> records that it draws none.
/// </para>
/// <para>
/// Writing a <c>DbSet&lt;T&gt;</c> requires choosing a column type, and a column type is a
/// value no source supplies. Each table is added by the developer who owns its epic, with the
/// open questions answered first. See <c>docs/work-distribution.md</c> for who owns which.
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
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Per-entity configuration lives in Data/Configurations/, one file per entity, applied
        // from the assembly. Keeping it out of this method stops this file growing into the
        // whole model.
        builder.ApplyConfigurationsFromAssembly(typeof(SutoliTeesDbContext).Assembly);
    }
}
