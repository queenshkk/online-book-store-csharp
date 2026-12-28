using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Infrastructure.Configurations
{
    public class BookConfiguration:IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(b => b.Isbn)
                .IsRequired()
                .HasMaxLength(13);
            builder.HasIndex(b => b.Isbn)
                .IsUnique();
            builder.Property(b=> b.PageCount)
                .IsRequired();
            builder.Property(b => b.Price)
               .HasColumnType("decimal(10,2)");

            builder.ToTable(t => t.HasCheckConstraint("CK_Book_PageCount", "[PageCount] > 0"));
            builder.ToTable(t => t.HasCheckConstraint("CK_Book_StockQuantity", "[StockQuantity] >= 0"));
            builder.ToTable(t => t.HasCheckConstraint("CK_Book_Price", "[Price] > 0"));
            builder.ToTable(t => t.HasCheckConstraint("CK_Book_PublishYear", "[PublishYear] >= 1450 AND [PublishYear] <= YEAR(GETDATE())"));
        }
    }
}
