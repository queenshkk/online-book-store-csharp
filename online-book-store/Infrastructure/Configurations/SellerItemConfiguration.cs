using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Infrastructure.Configurations
{
    /*sellerId : int, clé étrangère obligatoire vers sellers.id.
      bookId : int, clé étrangère obligatoire vers books.id.
      quantity_in_stock et price (voir book).

      La clé primaire est composée de (sellerId, bookId). Un vendeur ne peut donc proposer un même livre
      qu’une seule fois dans cette table. Le stock est propre au vendeur, le stock de la table livre n’est donc
      plus nécessaire, il faudra adapter la table et endpoints.
   */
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
