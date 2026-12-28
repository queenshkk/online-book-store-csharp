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

        public Client CreateClient(Client client)
        {
            var createdClient = context.Clients.Add(client);

            context.SaveChanges();

            return createdClient.Entity;
        }

        public bool EmailExists(string email, int id = 0)
        {
            return context.Clients.Any(c => c.Email == email && c.Id != id);
        }

        public void UpdateClient()
        {
            context.SaveChanges();
        }

        public bool HasCaddies(int id)
        {
            return context.Caddies.Any(c => c.ClientId == id);
        }

        public void DeleteClient(Client client)
        {
            context.Clients.Remove(client);
            context.SaveChanges();
        }
    }
}