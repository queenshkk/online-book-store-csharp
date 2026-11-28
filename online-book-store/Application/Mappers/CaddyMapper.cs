using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace OnlineBookStore.Application.Mappers
{
    [Mapper]
    public partial class CaddyMapper
    {
        public CaddyDTO ToDTO(Caddy caddy)
        {
            var amount = caddy.Amount;

            if (!caddy.Payed)
            {
                amount = caddy.CaddyItems.Sum(i => i.Book.Price * i.Quantity);
            }

            var dto = new CaddyDTO(caddy.Id, caddy.ClientId, caddy.Date, amount, caddy.Payed);

            return dto;
        }

        public CaddyItemDTO ToItemDTO(CaddyItem item)
        {
            var dto = new CaddyItemDTO(item.Id, item.BookId, item.Book.Title, item.Quantity, item.Book.Price);

            return dto;
        }

        public CaddyDetailDTO ToDetailDTO(Caddy caddy)
        {
            var caddyDto = ToDTO(caddy);

            var items = caddy.CaddyItems.Select(i => ToItemDTO(i)).ToList();

            var dto = new CaddyDetailDTO(caddyDto.Id, caddyDto.ClientId, caddyDto.Date, caddyDto.Amount, caddyDto.Payed, items);

            return dto;
        }
    }
}
