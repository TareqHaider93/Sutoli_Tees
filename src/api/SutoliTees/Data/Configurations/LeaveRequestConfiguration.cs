using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Leave;

namespace SutoliTees.Data.Configurations;

public sealed class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    public void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        var statusValues = string.Join(", ", LeaveStatus.All.Select(status => $"'{status}'"));

        builder.ToTable("leave_requests", table =>
        {
            table.HasCheckConstraint("ck_leave_requests_status", $"status IN ({statusValues})");

            // Second guard behind AC10.4.
            table.HasCheckConstraint("ck_leave_requests_dates", "end_date >= start_date");
        });

        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasColumnName("id");

        builder.Property(l => l.EmployeeId).HasColumnName("employee_id");
        builder.HasOne<Employee>().WithMany().HasForeignKey(l => l.EmployeeId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(l => l.StartDate).HasColumnName("start_date").HasColumnType("date");
        builder.Property(l => l.EndDate).HasColumnName("end_date").HasColumnType("date");

        builder.Property(l => l.Status)
            .HasColumnName("status")
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(LeaveStatus.All.Max(status => status.Length))
            .HasDefaultValue(LeaveStatus.Pending);

        builder.Property(l => l.WorkingDays).HasColumnName("working_days");

        // Serves the absence lookup and roster refusal 1.
        builder.HasIndex(l => new { l.EmployeeId, l.Status, l.StartDate, l.EndDate })
            .HasDatabaseName("ix_leave_requests_employee_id_status_start_date_end_date");
    }
}
