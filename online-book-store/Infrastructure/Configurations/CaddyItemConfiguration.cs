using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Infrastructure.Configurations
{
    public class CaddyItemConfiguration:IEntityTypeConfiguration<CaddyItem>
    {
        public void Configure(EntityTypeBuilder<CaddyItem> builder)
        {
            builder.HasIndex(ci => new { ci.CaddyId, ci.BookId})
                .IsUnique();
            builder.HasOne(ci => ci.Book)
                .WithMany(b => b.CaddyItems)
                .HasForeignKey(ci => ci.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t => t.HasCheckConstraint("CK_CaddyItem_Quantity", "[Quantity] > 0"));
        }
    }
}
