using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Infrastructure.Configurations
{
    public class CaddyConfiguration:IEntityTypeConfiguration<Caddy>
    {
        public void Configure(EntityTypeBuilder<Caddy> builder)
        {
            builder.Property(c => c.Date)
                .IsRequired();
            builder.Property(c => c.Amount)
                 .HasColumnType("decimal(10,2)");
            builder.Property(c => c.Payed)
                .HasDefaultValue(false);
            builder.HasMany(c => c.CaddyItems)
                .WithOne(ci => ci.Caddy)
                .HasForeignKey(ci => ci.CaddyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(t => t.HasCheckConstraint("CK_Caddy_Amount", "[Amount] >= 0"));
        }
    }
}
