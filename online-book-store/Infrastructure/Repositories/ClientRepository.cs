using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Infrastructure.Repositories
{
    public class ClientRepository(TodoContext context)
    {
        public List<Client> GetAllClients()
        {
            return context.Clients.ToList();
        }

        public Client? GetClientById(int id)
        {
            return context.Clients
                .Include(c => c.Caddies)
                .ThenInclude(c => c.CaddyItems)
                .ThenInclude(i => i.Book)
                .FirstOrDefault(c => c.Id == id);
        }
    }
}