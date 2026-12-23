using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;

namespace SutoliTees.Data.Configurations;

public sealed class OwnershipChangeConfiguration : IEntityTypeConfiguration<OwnershipChange>
{
    public void Configure(EntityTypeBuilder<OwnershipChange> builder)
    {
        builder.ToTable("lead_owner_history");

        builder.HasKey(h => h.Sequence);
        builder.Property(h => h.Sequence).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(h => h.LeadId).HasColumnName("lead_id");

        builder.Property(h => h.OwnerEmployeeId).HasColumnName("owner_id");
        builder.HasOne<Employee>().WithMany().HasForeignKey(h => h.OwnerEmployeeId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(h => h.ChangedAt).HasColumnName("changed_at");

        builder.HasIndex(h => new { h.LeadId, h.Sequence }).HasDatabaseName("ix_lead_owner_history_lead_id");
    }
}
