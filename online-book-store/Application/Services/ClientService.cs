using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Application.Mappers;
using OnlineBookStore.Infrastructure.Repositories;
using System.ComponentModel.DataAnnotations;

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

        public ClientDTO CreateClient(ClientCreateDTO dto)
        {
            var client = mapper.ToCreateEntity(dto);

            client.LastName = client.LastName.Trim();
            client.FirstName = client.FirstName.Trim();
            client.Email = client.Email.Trim();
            client.Address = client.Address.Trim();
            client.PostalCode = client.PostalCode.Trim();
            client.City = client.City.Trim();
            client.Country = client.Country.Trim();
            client.PhoneNumber = client.PhoneNumber?.Trim();

            var createdClient = repository.CreateClient(client);
            var createdClientDto = mapper.ToDTO(createdClient);

            return createdClientDto;
        }

        public bool EmailExists(string email, int id = 0)
        {
            return repository.EmailExists(email.Trim(), id);
        }

        public bool IsValidClient(ClientCreateDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.LastName) ||
                string.IsNullOrWhiteSpace(dto.FirstName) ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Address) ||
                string.IsNullOrWhiteSpace(dto.PostalCode) ||
                string.IsNullOrWhiteSpace(dto.City) ||
                string.IsNullOrWhiteSpace(dto.Country))
            {
                return false;
            }

            if (dto.LastName.Trim().Length > 50 ||
                dto.FirstName.Trim().Length > 50 ||
                dto.Email.Trim().Length > 254 ||
                dto.Address.Trim().Length > 200 ||
                dto.PostalCode.Trim().Length > 20 ||
                dto.City.Trim().Length > 100 ||
                dto.Country.Trim().Length > 100 ||
                dto.PhoneNumber?.Trim().Length > 30)
            {
                return false;
            }

            if (!new EmailAddressAttribute().IsValid(dto.Email.Trim()))
            {
                return false;
            }

            return true;
        }

        public bool UpdateClient(int id, ClientCreateDTO dto)
        {
            var client = repository.GetClientById(id);

            if (client == null)
            {
                return false;
            }

            client.LastName = dto.LastName.Trim();
            client.FirstName = dto.FirstName.Trim();
            client.Email = dto.Email.Trim();
            client.Address = dto.Address.Trim();
            client.PostalCode = dto.PostalCode.Trim();
            client.City = dto.City.Trim();
            client.Country = dto.Country.Trim();
            client.PhoneNumber = dto.PhoneNumber?.Trim();

            repository.UpdateClient();

            return true;
        }

        public bool HasCaddies(int id)
        {
            return repository.HasCaddies(id);
        }

        public bool DeleteClient(int id)
        {
            var client = repository.GetClientById(id);

            if (client == null)
            {
                return false;
            }

            repository.DeleteClient(client);

            return true;
        }
    }
}
