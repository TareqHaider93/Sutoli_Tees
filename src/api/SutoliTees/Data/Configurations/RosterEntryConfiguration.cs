using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutoliTees.Domain.Employees;
using SutoliTees.Domain.Roster;
using SutoliTees.Domain.Shifts;

namespace SutoliTees.Data.Configurations;

public sealed class RosterEntryConfiguration : IEntityTypeConfiguration<RosterEntry>
{
    public void Configure(EntityTypeBuilder<RosterEntry> builder)
    {
        builder.ToTable("roster_entries");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");

        builder.Property(e => e.EmployeeId).HasColumnName("employee_id");
        builder.HasOne<Employee>().WithMany().HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ShiftId).HasColumnName("shift_id");
        builder.HasOne<Shift>().WithMany().HasForeignKey(e => e.ShiftId).OnDelete(DeleteBehavior.Restrict);

        // A weekday plus the week it belongs to (GR-064), so the roster repeats week to week.
        builder.Property(e => e.Weekday).HasColumnName("weekday");
        builder.Property(e => e.WeekStart).HasColumnName("week_start").HasColumnType("date");

        // One entry per person per shift per weekday per week: the same person in both shifts on
        // the same date is two rows and is refused by the endpoint (GR-044), while the same entry
        // twice is a duplicate (GR-052).
        builder.HasIndex(e => new { e.EmployeeId, e.WeekStart, e.Weekday, e.ShiftId })
            .IsUnique()
            .HasDatabaseName("ix_roster_entries_employee_id_week_start_weekday_shift_id");

        // Serves the week read and the per-day conflict check.
        builder.HasIndex(e => new { e.WeekStart, e.Weekday })
            .HasDatabaseName("ix_roster_entries_week_start_weekday");
    }
}
