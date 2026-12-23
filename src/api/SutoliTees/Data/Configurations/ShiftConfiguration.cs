using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutoliTees.Domain.Shifts;

namespace SutoliTees.Data.Configurations;

public sealed class ShiftConfiguration : IEntityTypeConfiguration<Shift>
{
    public void Configure(EntityTypeBuilder<Shift> builder)
    {
        var names = string.Join(", ", Shift.Names.Select(name => $"'{name}'"));

        // The check refuses a third shift even from a hand-written SQL insert, behind invariant S1.
        builder.ToTable("shifts", table =>
            table.HasCheckConstraint("ck_shifts_name", $"name IN ({names})"));

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");

        builder.Property(s => s.Name).HasColumnName("name").IsRequired().IsUnicode().HasMaxLength(Shift.NameMaxLength);

        // ADR 0016 GR-027: a shift is a UTC instant, not a wall-clock definition.
        builder.Property(s => s.StartAt).HasColumnName("start_at");
        builder.Property(s => s.EndAt).HasColumnName("end_at");
    }
}
