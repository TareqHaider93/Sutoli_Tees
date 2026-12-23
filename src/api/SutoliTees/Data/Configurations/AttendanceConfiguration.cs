using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutoliTees.Domain.Attendance;
using SutoliTees.Domain.Employees;

namespace SutoliTees.Data.Configurations;

public sealed class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.ToTable("attendance");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id");

        builder.Property(a => a.EmployeeId).HasColumnName("employee_id");
        builder.HasOne<Employee>().WithMany().HasForeignKey(a => a.EmployeeId).OnDelete(DeleteBehavior.Restrict);

        // ADR 0002: stored UTC; judged in Dhaka only when a date is decided.
        builder.Property(a => a.CheckedInAt).HasColumnName("checked_in_at");
        builder.Property(a => a.CheckedOutAt).HasColumnName("checked_out_at");

        // PENDING (design waiting item 4): the checked-in literal is not ruled, so no length is
        // fixed from it; the column is nvarchar(max) until the spelling is confirmed.
        builder.Property(a => a.State).HasColumnName("state").IsRequired().IsUnicode();

        // Serves the caller's open-record lookup and the per-minute job's scan.
        builder.HasIndex(a => new { a.EmployeeId, a.CheckedInAt })
            .HasDatabaseName("ix_attendance_employee_id_checked_in_at");
    }
}
