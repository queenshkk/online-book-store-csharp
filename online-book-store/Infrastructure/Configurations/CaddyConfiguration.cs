using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Infrastructure.Configurations
{
    /*id : int, clé primaire.
      clientId : int, clé étrangère obligatoire vers clients.id.
      date : DateTime, obligatoire, date de création du panier.
      amount : decimal, précision (10,2), supérieur ou égal à 0, calculé par l’application.
      payed : bool, obligatoire, valeur par défaut false.

      Relations : un panier appartient à un seul client et contient 0 à N lignes. Un panier vide est autorisé
      tant qu’il n’est pas payé.
    */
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
