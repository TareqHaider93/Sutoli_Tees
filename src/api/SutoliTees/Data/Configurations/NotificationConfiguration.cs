using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leads;
using SutoliTees.Domain.Notifications;

namespace SutoliTees.Data.Configurations;

public sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("notifications");

        builder.HasKey(n => n.Id);
        builder.Property(n => n.Id).HasColumnName("id");

        builder.Property(n => n.EmployeeId).HasColumnName("employee_id");
        builder.HasOne<Employee>().WithMany().HasForeignKey(n => n.EmployeeId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(n => n.LeadId).HasColumnName("lead_id");
        builder.HasOne<Lead>().WithMany().HasForeignKey(n => n.LeadId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(n => n.Kind).HasColumnName("kind").IsRequired().IsUnicode().HasMaxLength(64);
        builder.Property(n => n.Body).HasColumnName("body").IsRequired().IsUnicode();
        builder.Property(n => n.CreatedAt).HasColumnName("created_at");
        builder.Property(n => n.ReadAt).HasColumnName("read_at");

        builder.HasIndex(n => new { n.EmployeeId, n.CreatedAt }).HasDatabaseName("ix_notifications_employee_id_created_at");
        builder.HasIndex(n => n.LeadId).HasDatabaseName("ix_notifications_lead_id");
    }
}
