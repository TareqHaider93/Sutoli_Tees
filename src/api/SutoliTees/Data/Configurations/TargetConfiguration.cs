using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Targets;

namespace SutoliTees.Data.Configurations;

public sealed class TargetConfiguration : IEntityTypeConfiguration<Target>
{
    public void Configure(EntityTypeBuilder<Target> builder)
    {
        // The month check ck_targets_month is added in SutoliTeesDbContext.OnModelCreating, because
        // its SQL differs by provider (LIKE on SQL Server, GLOB on SQLite). ADR 0025.
        builder.ToTable("targets");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");

        builder.Property(t => t.EmployeeId).HasColumnName("employee_id");
        builder.HasOne<Employee>().WithMany().HasForeignKey(t => t.EmployeeId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.Month).HasColumnName("month").IsRequired().IsUnicode().HasMaxLength(7);
        builder.Property(t => t.Amount).HasColumnName("amount").HasColumnType("decimal(18,2)");

        // One row per salesperson per calendar month (GR-060).
        builder.HasIndex(t => new { t.EmployeeId, t.Month })
            .IsUnique()
            .HasDatabaseName("ux_targets_employee_id_month");
    }
}
