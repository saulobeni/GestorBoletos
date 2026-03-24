using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GestorBoletos.Domain.Entities;

namespace GestorBoletos.Infrastructure.Data.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("customers");

            builder.HasKey(c => c.id);

            builder.Property(c => c.name)
                .IsRequired();

            builder.Property(c => c.document)
                .IsRequired();

            builder.Property(c => c.email);
        }
    }
}
