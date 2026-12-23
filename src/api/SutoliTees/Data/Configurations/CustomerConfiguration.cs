using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutoliTees.Domain.Customers;

namespace SutoliTees.Data.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");

        // nvarchar, never varchar: varchar turns a Bangla name into question marks (SRS-065).
        // No unique index: two customers may share a name.
        builder.Property(c => c.Name).HasColumnName("name").IsRequired().IsUnicode();
    }
}
