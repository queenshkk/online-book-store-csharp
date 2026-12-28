using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Infrastructure.Repositories
{
    public class SellerRepository(TodoContext context)
    {
        public List<Seller> GetAllSellers()
        {
            return context.Sellers.ToList();
        }

        public Seller? GetSellerById(int id)
        {
            return context.Sellers
                .Include(s => s.SellerItems)
                .ThenInclude(si => si.Book)
                .FirstOrDefault(s => s.Id == id);
        }

        public Book? GetBookById(int id)
        {
            return context.Books.FirstOrDefault(b => b.Id == id);
        }

        public void CreateSellerItem(SellerItem item)
        {
            context.SellerItems.Add(item);
            context.SaveChanges();
        }

        public void UpdateSellerItem()
        {
            context.SaveChanges();
        }

        public void DeleteSellerItem(SellerItem item)
        {
            context.SellerItems.Remove(item);
            context.SaveChanges();
        }

        public Seller CreateSeller(Seller seller)
        {
            var createdSeller = context.Sellers.Add(seller);

            context.SaveChanges();

            return createdSeller.Entity;
        }

        public bool TvaExists(string tva)
        {
            return context.Sellers.Any(s => s.TVA == tva);
        }
    }
}
