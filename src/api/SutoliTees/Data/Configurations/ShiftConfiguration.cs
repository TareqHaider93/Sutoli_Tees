using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutoliTees.Domain.Shifts;

namespace SutoliTees.Data.Configurations;

public sealed class ShiftConfiguration : IEntityTypeConfiguration<Shift>
{
    public void Configure(EntityTypeBuilder<Shift> builder)
    {
        builder.ToTable("shifts");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");

        builder.Property(s => s.Name).HasColumnName("name").IsRequired().IsUnicode().HasMaxLength(200);

        // A shift is a wall-clock definition of the company's day, not an instant, so the column
        // holds a time and no offset (GR-027).
        builder.Property(s => s.StartTime).HasColumnName("start_time").HasColumnType("time");
        builder.Property(s => s.EndTime).HasColumnName("end_time").HasColumnType("time");
    }
}
