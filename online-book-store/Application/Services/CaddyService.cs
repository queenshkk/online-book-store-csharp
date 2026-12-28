using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Application.Mappers;
using OnlineBookStore.Domain.Entities;
using OnlineBookStore.Infrastructure.Repositories;

namespace OnlineBookStore.Application.Services
{
    public class CaddyService(CaddyRepository repository, CaddyMapper mapper, ClientMapper clientMapper)
    {
        public List<CaddyDTO> GetAllCaddies(int? clientId, DateTime? from, DateTime? to, bool? payed)
        {
            var caddies = repository.GetAllCaddies(clientId, from, to, payed);

            var caddyDtos = caddies.Select(c => mapper.ToDTO(c)).ToList();

            return caddyDtos;
        }

        public CaddyDetailDTO? GetCaddyById(int id)
        {
            var caddy = repository.GetCaddyById(id);

            if (caddy == null)
            {
                return null;
            }

            var caddyDto = mapper.ToDetailDTO(caddy);

            return caddyDto;
        }

        public CaddyDTO? CreateCaddy(int clientId)
        {
            if (!repository.ClientExists(clientId))
            {
                return null;
            }

            var caddy = new Caddy
            {
                ClientId = clientId,
                Date = DateTime.Now,
                Amount = 0,
                Payed = false
            };

            var createdCaddy = repository.CreateCaddy(caddy);

            var caddyDto = mapper.ToDTO(createdCaddy);

            return caddyDto;
        }

        public ClientDTO? GetClientByCaddyId(int id)
        {
            var caddy = repository.GetCaddyById(id);

            if (caddy == null)
            {
                return null;
            }

            var clientDto = clientMapper.ToDTO(caddy.Client);

            return clientDto;
        }

        public List<CaddyItemDTO>? GetItems(int id)
        {
            var caddy = repository.GetCaddyById(id);

            if (caddy == null)
            {
                return null;
            }

            var items = caddy.CaddyItems
                .Select(i => mapper.ToItemDTO(i)).ToList();

            return items;
        }

        public CaddyItemDTO? GetItem(int id, int itemId)
        {
            var caddy = repository.GetCaddyById(id);

            if (caddy == null)
            {
                return null;
            }

            var item = caddy.CaddyItems
                .FirstOrDefault(i => i.Id == itemId);

            if (item == null)
            {
                return null;
            }

            var itemDto = mapper.ToItemDTO(item);

            return itemDto;
        }

        public string AddItems(int id, List<CaddyItemCreateDTO> dtos)
        {
            var caddy = repository.GetCaddyById(id);

            if (caddy == null)
            {
                return "NotFound";
            }

            if (caddy.Payed)
            {
                return "Conflict";
            }

            if (dtos.Count == 0)
            {
                return "BadRequest";
            }

            var items = new List<CaddyItem>();

            foreach (var dto in dtos)
            {
                if (dto.Quantity <= 0)
                {
                    return "BadRequest";
                }

                var book = repository.GetBookById(dto.BookId);

                if (book == null)
                {
                    return "BadRequest";
                }

                if (caddy.CaddyItems.Any(i => i.BookId == dto.BookId) ||
                    items.Any(i => i.BookId == dto.BookId))
                {
                    return "Conflict";
                }

                var item = new CaddyItem
                {
                    CaddyId = id,
                    BookId = dto.BookId,
                    Book = book,
                    Quantity = dto.Quantity
                };

                items.Add(item);
            }

            var currentAmount = caddy.CaddyItems.Sum(i => i.Book.Price * i.Quantity);

            var newItemsAmount = items.Sum(i => i.Book.Price * i.Quantity);

            var amount = currentAmount + newItemsAmount;


            if (amount > 99999999.99m)
            {
                return "BadRequest";
            }

            caddy.Amount = amount;

            repository.AddItems(items);
            repository.SaveChanges();

            return "Created";
        }

        public string UpdateItem(int id, int itemId, CaddyItemUpdateDTO dto)
        {
            var caddy = repository.GetCaddyById(id);

            if (caddy == null)
            {
                return "NotFound";
            }

            var item = caddy.CaddyItems
                .FirstOrDefault(i => i.Id == itemId);

            if (item == null)
            {
                return "NotFound";
            }

            if (caddy.Payed)
            {
                return "Conflict";
            }

            if (dto.Quantity <= 0)
            {
                return "BadRequest";
            }

            var amount = caddy.CaddyItems
                .Where(i => i.Id != itemId)
                .Sum(i => i.Book.Price * i.Quantity);

            amount += item.Book.Price * dto.Quantity;

            if (amount > 99999999.99m)
            {
                return "BadRequest";
            }

            item.Quantity = dto.Quantity;
            caddy.Amount = amount;

            repository.SaveChanges();

            return "Updated";
        }

        public string DeleteItem(int id, int itemId)
        {
            var caddy = repository.GetCaddyById(id);

            if (caddy == null)
            {
                return "NotFound";
            }

            var item = caddy.CaddyItems
                .FirstOrDefault(i => i.Id == itemId);

            if (item == null)
            {
                return "NotFound";
            }

            if (caddy.Payed)
            {
                return "Conflict";
            }

            caddy.Amount = caddy.CaddyItems
                .Where(i => i.Id != itemId)
                .Sum(i => i.Book.Price * i.Quantity);

            repository.DeleteItem(item);
            repository.SaveChanges();

            return "Deleted";
        }

        public string DeleteCaddy(int id)
        {
            var caddy = repository.GetCaddyById(id);

            if (caddy == null)
            {
                return "NotFound";
            }

            if (caddy.Payed)
            {
                return "Conflict";
            }

            repository.DeleteCaddy(caddy);

            return "Deleted";
        }
    }
}