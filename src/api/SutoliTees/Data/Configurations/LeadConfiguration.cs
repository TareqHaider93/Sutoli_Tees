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
        builder.ToTable("leads");

        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasColumnName("id");

        // No cascade: removing a customer or an employee must never silently remove leads.
        builder.Property(l => l.CustomerId).HasColumnName("customer_id");
        builder.HasOne<Customer>().WithMany().HasForeignKey(l => l.CustomerId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(l => l.OwnerEmployeeId).HasColumnName("owner_id");
        builder.HasOne<Employee>().WithMany().HasForeignKey(l => l.OwnerEmployeeId).OnDelete(DeleteBehavior.Restrict);

        // No bound: GR-046 leaves open whether one exists.
        builder.Property(l => l.Quantity).HasColumnName("quantity");

        // nvarchar, never varchar: free text may be written in Bangla (SRS-065).
        builder.Property(l => l.Sizes).HasColumnName("sizes").IsRequired().IsUnicode();
        builder.Property(l => l.Colours).HasColumnName("colours").IsRequired().IsUnicode();

        builder.Property(l => l.Deadline).HasColumnName("deadline").HasColumnType("date");

        // Serves the scope filter and the list order in one index.
        builder.HasIndex(l => new { l.OwnerEmployeeId, l.Deadline, l.Id }).HasDatabaseName("ix_leads_owner_id_deadline");
    }
}
