using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Infrastructure.Repositories
{
    public class CaddyRepository(TodoContext context)
    {
        public List<Caddy> GetAllCaddies(int? clientId, DateTime? from, DateTime? to, bool? payed)
        {
            var query = context.Caddies
                .Include(c => c.CaddyItems)
                .ThenInclude(i => i.Book)
                .AsQueryable();

            if (clientId != null)
            {
                query = query.Where(c => c.ClientId == clientId);
            }

            if (from != null)
            {
                query = query.Where(c => c.Date.Date >= from.Value.Date);
            }

            if (to != null)
            {
                query = query.Where(c => c.Date.Date <= to.Value.Date);
            }

            if (payed != null)
            {
                query = query.Where(c => c.Payed == payed);
            }

            var caddies = query.ToList();

            return caddies;
        }

        public Caddy? GetCaddyById(int id)
        {
            return context.Caddies
                .Include(c => c.Client)
                .Include(c => c.CaddyItems)
                .ThenInclude(i => i.Book)
                .FirstOrDefault(c => c.Id == id);
        }

        public bool ClientExists(int id)
        {
            return context.Clients.Any(c => c.Id == id);
        }

        public Book? GetBookById(int id)
        {
            return context.Books.FirstOrDefault(b => b.Id == id);
        }

        public Caddy CreateCaddy(Caddy caddy)
        {
            var createdCaddy = context.Caddies.Add(caddy);

            context.SaveChanges();

            return createdCaddy.Entity;
        }

        public void AddItems(List<CaddyItem> items)
        {
            context.CaddyItems.AddRange(items);
        }

        public void DeleteItem(CaddyItem item)
        {
            context.CaddyItems.Remove(item);
        }

        public void SaveChanges()
        {
            context.SaveChanges();
        }

        public void DeleteCaddy(Caddy caddy)
        {
            context.Caddies.Remove(caddy);
            context.SaveChanges();
        }
    }
}
