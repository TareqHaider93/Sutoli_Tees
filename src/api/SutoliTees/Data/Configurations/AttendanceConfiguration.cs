using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutoliTees.Domain.Attendance;
using SutoliTees.Domain.Employees;

namespace SutoliTees.Data.Configurations;

public sealed class AttendanceConfiguration : IEntityTypeConfiguration<AttendanceRecord>
{
    public void Configure(EntityTypeBuilder<AttendanceRecord> builder)
    {
        builder.ToTable("attendance");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id");

        builder.Property(a => a.EmployeeId).HasColumnName("employee_id");
        builder.HasOne<Employee>().WithMany().HasForeignKey(a => a.EmployeeId).OnDelete(DeleteBehavior.Restrict);

        // Convention 3 of GR-054 stores timestamps as datetime2(3) in UTC, and SQL Server has no
        // offset to put in such a column. The instant is therefore written as its UTC wall clock
        // and read back as UTC, so a stored value can never be re-read as local time.
        builder.Property(a => a.CheckedInAt)
            .HasColumnName("checked_in_at")
            .HasColumnType("datetime2(3)")
            .HasConversion(utc => utc.UtcDateTime, stored => AsUtc(stored));

        // checked_out_at is nullable because the source says a value is absent until check-out.
        builder.Property(a => a.CheckedOutAt)
            .HasColumnName("checked_out_at")
            .HasColumnType("datetime2(3)")
            .HasConversion(utc => utc!.Value.UtcDateTime, stored => AsUtc(stored));

        // Serves "is this person checked in right now" and the attendance list order.
        builder.HasIndex(a => new { a.EmployeeId, a.CheckedInAt })
            .HasDatabaseName("ix_attendance_employee_id_checked_in_at");
    }

    private static DateTimeOffset AsUtc(DateTime stored) =>
        new(DateTime.SpecifyKind(stored, DateTimeKind.Utc));
}
