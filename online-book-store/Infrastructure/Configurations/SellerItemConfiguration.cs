using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Infrastructure.Configurations
{
    public class SellerItemConfiguration:IEntityTypeConfiguration<SellerItem>
    {
        public void Configure(EntityTypeBuilder<SellerItem> builder)
        {
            builder.HasKey(si => new { si.SellerId, si.BookId});
            builder.Property(si => si.QuantityStock)
                .IsRequired();
            builder.Property(si => si.Price)
                .HasColumnType("decimal(10,2)");
            builder.HasOne(si => si.Seller)
                .WithMany(s => s.SellerItems)
                .HasForeignKey(si => si.SellerId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(si => si.Book)
                .WithMany(b => b.SellerItems)
                .HasForeignKey(si => si.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t => t.HasCheckConstraint("CK_SellerItem_QuantityInStock", "[QuantityStock] >= 0"));
            builder.ToTable(t => t.HasCheckConstraint("CK_SellerItem_Price", "[Price] > 0"));
        }
    }
}
