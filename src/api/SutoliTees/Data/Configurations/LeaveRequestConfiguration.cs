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

        // The check refuses a fifth state even from a hand-written SQL insert, behind LeaveRequest.
        builder.ToTable("leave_requests", table =>
        {
            table.HasCheckConstraint("ck_leave_requests_status", $"status IN ({statusValues})");
            table.HasCheckConstraint("ck_leave_requests_dates", "end_date >= start_date");
        });

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("id");

        builder.Property(r => r.EmployeeId).HasColumnName("employee_id");
        builder.HasOne<Employee>().WithMany().HasForeignKey(r => r.EmployeeId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.StartDate).HasColumnName("start_date").HasColumnType("date");
        builder.Property(r => r.EndDate).HasColumnName("end_date").HasColumnType("date");

        builder.Property(r => r.WorkingDayCount).HasColumnName("working_days");

        builder.Property(r => r.Status)
            .HasColumnName("status")
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(LeaveStatus.All.Max(status => status.Length))
            .HasDefaultValue(LeaveStatus.Pending);

        // Serves the absence check: approved leave covering one date for one person.
        builder.HasIndex(r => new { r.EmployeeId, r.Status, r.StartDate, r.EndDate })
            .HasDatabaseName("ix_leave_requests_employee_id_status_dates");
    }
}
