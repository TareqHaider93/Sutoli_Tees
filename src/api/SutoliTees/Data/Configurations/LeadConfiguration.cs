using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutoliTees.Domain.Customers;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;

namespace SutoliTees.Data.Configurations;

public sealed class LeadConfiguration : IEntityTypeConfiguration<Lead>
{
    public void Configure(EntityTypeBuilder<Lead> builder)
    {
        var stageValues = string.Join(", ", Stages.All.Select(stage => $"'{stage}'"));
        builder.ToTable("leads", table =>
        {
            table.HasCheckConstraint("ck_leads_stage", $"stage IN ({stageValues})");

            // A lost lead has a reason and no other lead has one (SRS-004, model ruling 2026-12-23).
            table.HasCheckConstraint(
                "ck_leads_lost_reason",
                $"(stage = '{Stages.Lost}' AND lost_reason IS NOT NULL) OR (stage <> '{Stages.Lost}' AND lost_reason IS NULL)");

            // GR-046 (ADR 0017): a whole number of 1 or more, no maximum.
            table.HasCheckConstraint("ck_leads_quantity", "quantity >= 1");

            // GR-056 (ADR 0019): a won lead always carries an amount.
            table.HasCheckConstraint(
                "ck_leads_amount",
                $"stage <> '{Stages.Won}' OR amount IS NOT NULL");
        });

        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasColumnName("id");

        // No cascade: removing a customer or an employee must never silently remove leads.
        builder.Property(l => l.CustomerId).HasColumnName("customer_id");
        builder.HasOne<Customer>().WithMany().HasForeignKey(l => l.CustomerId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(l => l.OwnerEmployeeId).HasColumnName("owner_id");
        builder.HasOne<Employee>().WithMany().HasForeignKey(l => l.OwnerEmployeeId).OnDelete(DeleteBehavior.Restrict);

        // GR-046 (ADR 0017): a whole number of 1 or more, no maximum — the check constraint above.
        builder.Property(l => l.Quantity).HasColumnName("quantity");

        // nvarchar, never varchar: free text may be written in Bangla (SRS-065).
        builder.Property(l => l.Sizes).HasColumnName("sizes").IsRequired().IsUnicode();
        builder.Property(l => l.Colours).HasColumnName("colours").IsRequired().IsUnicode();

        builder.Property(l => l.Deadline).HasColumnName("deadline").HasColumnType("date");

        // The default only fills rows stored before this column existed.
        builder.Property(l => l.Stage)
            .HasColumnName("stage")
            .HasMaxLength(Stages.All.Max(stage => stage.Length))
            .HasDefaultValue(Stages.New);

        builder.Property(l => l.LostReason).HasColumnName("lost_reason").IsUnicode();

        builder.Property(l => l.FirstContactedAt).HasColumnName("first_contacted_at");

        // decimal(18,2), never float (GR-057 — ADR 0019). Nullable while the lead is open (GR-056).
        builder.Property(l => l.Amount).HasColumnName("amount").HasColumnType("decimal(18,2)");

        // A nullable calendar date, no default (GR-067 — ADR 0020).
        builder.Property(l => l.NextFollowUpDate).HasColumnName("next_follow_up_date").HasColumnType("date");

        // The two moment columns (ADR 0025): UTC instants set in code, never a database default.
        builder.Property(l => l.CreatedAt).HasColumnName("created_at");
        builder.Property(l => l.StageChangedAt).HasColumnName("stage_changed_at");

        // The name belongs to the customers table (ADR 0025); the lead's property is transient.
        builder.Ignore(l => l.CustomerName);

        // Reached only through its lead: no DbSet, so nothing else writes a history row.
        builder.HasMany(l => l.History).WithOne().HasForeignKey(h => h.LeadId).OnDelete(DeleteBehavior.Restrict);

        // Serves the scope filter and the list order in one index.
        builder.HasIndex(l => new { l.OwnerEmployeeId, l.Deadline, l.Id }).HasDatabaseName("ix_leads_owner_id_deadline");

        // ADR 0017 Consequences, ADR 0025: the rank's open-lead count and the GR-039 tie-break.
        builder.HasIndex(l => new { l.OwnerEmployeeId, l.Stage }).HasDatabaseName("ix_leads_owner_id_stage");
        builder.HasIndex(l => new { l.OwnerEmployeeId, l.CreatedAt }).HasDatabaseName("ix_leads_owner_id_created_at");
    }
}
