using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Infrastructure.Configurations
{   
    public class ClientConfiguration:IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.Property(c => c.LastName)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(c => c.FirstName)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(254);
            builder.HasIndex(c => c.Email)
                .IsUnique();
            builder.Property(c => c.Address)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(c => c.PostalCode)
                .IsRequired()
                .HasMaxLength(20);
            builder.Property(c => c.City)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(c => c.Country)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(c => c.PhoneNumber)
                .HasMaxLength(30)
                .IsRequired(false);
            builder.HasMany(c => c.Caddies)
                .WithOne(ca => ca.Client)
                .HasForeignKey(ca => ca.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
