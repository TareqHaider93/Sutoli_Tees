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

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("id");

        // No cascade: removing an employee or a shift must never silently delete the roster.
        builder.Property(r => r.EmployeeId).HasColumnName("employee_id");
        builder.HasOne<Employee>().WithMany().HasForeignKey(r => r.EmployeeId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.ShiftId).HasColumnName("shift_id");
        builder.HasOne<Shift>().WithMany().HasForeignKey(r => r.ShiftId).OnDelete(DeleteBehavior.Restrict);

        // ADR 0020 GR-064: a calendar date judged in Dhaka, not a weekday plus week.
        builder.Property(r => r.Day).HasColumnName("day").HasColumnType("date");

        // ADR 0017 GR-044: one shift per person per day — the database backstop the domain also refuses.
        builder.HasIndex(r => new { r.EmployeeId, r.Day })
            .IsUnique()
            .HasDatabaseName("ux_roster_entries_employee_id_day");

        // Serves the week read and the scope filter in one index.
        builder.HasIndex(r => new { r.Day, r.EmployeeId })
            .HasDatabaseName("ix_roster_entries_day_employee_id");
    }
}
