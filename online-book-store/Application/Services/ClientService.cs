using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Application.Mappers;
using OnlineBookStore.Infrastructure.Repositories;

namespace OnlineBookStore.Application.Services
{
    public class ClientService(ClientRepository repository, ClientMapper mapper, BookMapper bookMapper, CaddyService caddyService)
    {
        public List<ClientDTO> GetAllClients()
        {
            var clients = repository.GetAllClients();

            var clientDtos = clients.Select(c => mapper.ToDTO(c)).ToList();

            return clientDtos;
        }

        public ClientDTO? GetClientById(int id)
        {
            var client = repository.GetClientById(id);

            if (client == null)
            {
                return null;
            }

            var clientDto = mapper.ToDTO(client);

            return clientDto;
        }

        public List<CaddyDTO>? GetCaddiesByClientId(int id, DateTime? from, DateTime? to, bool? payed)
        {
            var client = repository.GetClientById(id);

            if (client == null)
            {
                return null;
            }

            var caddies = caddyService.GetAllCaddies(id, from, to, payed);

            return caddies;
        }

        public CaddyDTO? CreateCaddy(int id)
        {
            var caddy = caddyService.CreateCaddy(id);

            return caddy;
        }

        public List<BookDTO>? GetBooksByClientId(int id)
        {
            var client = repository.GetClientById(id);

            if (client == null)
            {
                return null;
            }

            var bookDtos = new List<BookDTO>();

            foreach (var caddy in client.Caddies)
            {
                if (caddy.Payed)
                {
                    foreach (var item in caddy.CaddyItems)
                    {
                        if (!bookDtos.Any(b => b.Id == item.BookId))
                        {
                            var bookDto = bookMapper.ToDTO(item.Book);

                            bookDtos.Add(bookDto);
                        }
                    }
                }
            }

            return bookDtos;
        }

    }
}
