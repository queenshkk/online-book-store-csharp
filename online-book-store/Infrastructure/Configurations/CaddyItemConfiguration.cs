using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Infrastructure.Configurations
{
    public class CaddyItemConfiguration:IEntityTypeConfiguration<CaddyItem>
    {
        /*id : int, clé primaire.
          caddyId : int, clé étrangère obligatoire vers caddies.id.
          bookId : int, clé étrangère obligatoire vers books.id.
          sellerId : int, clé étrangère obligatoire vers seller.id.
          quantity : int, strictement supérieur à 0.

          Relations : chaque ligne appartient à un panier et référence un livre.
          Une contrainte d’unicité sur (caddyId, bookId, sellerId) empêche la présence de plusieurs lignes pour
          le même livre dans un panier. Pour augmenter la quantité, il faut modifier la ligne existante.
        */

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
