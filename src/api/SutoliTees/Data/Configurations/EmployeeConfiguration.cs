using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutoliTees.Auth;
using SutoliTees.Domain.Employees;

namespace SutoliTees.Data.Configurations;

public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    // ASP.NET Core Identity's user-name length, so the sign-in user of ADR 0011 can carry the same value.
    private const int LoginMaxLength = 256;

    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        var roleValues = string.Join(", ", Roles.All.Select(role => $"'{role}'"));

        // The check refuses a fifth role even from a hand-written SQL insert, behind Employee.Create.
        builder.ToTable("employees", table =>
            table.HasCheckConstraint("ck_employees_role", $"role IN ({roleValues})"));

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");

        // nvarchar, never varchar: varchar turns a Bangla name into question marks (SRS-065).
        builder.Property(e => e.Name).HasColumnName("name").IsRequired().IsUnicode();

        builder.Property(e => e.Role)
            .HasColumnName("role")
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(Roles.All.Max(role => role.Length));

        builder.Property(e => e.IsSenior).HasColumnName("is_senior");

        // No unique index: whether two employees may share a login is unruled (story 002, GR-011).
        builder.Property(e => e.Login)
            .HasColumnName("login")
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(LoginMaxLength);

        // ADR 0012 (GR-014): a manager's team is every employee whose nullable manager column
        // names that manager. On employees, so no table is added; no cascade, as elsewhere.
        builder.Property(e => e.ManagerEmployeeId).HasColumnName("manager");
        builder.HasOne<Employee>()
            .WithMany()
            .HasForeignKey(e => e.ManagerEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
