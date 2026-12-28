using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace OnlineBookStore.Application.Mappers
{
    [Mapper]
    public partial class SellerMapper
    {
        public partial SellerDTO ToDTO(Seller entity);

        public SellerBookDTO ToBookDTO(SellerItem item)
        {
            var dto = new SellerBookDTO(
                item.BookId,
                item.Book.Title,
                item.QuantityStock,
                item.Price);

            return dto;
        }

        public BookSellerDTO ToSellerDTO(SellerItem item)
        {
            var dto = new BookSellerDTO(
                item.SellerId,
                item.Seller.Name,
                item.QuantityStock,
                item.Price);

            return dto;
        }

        public partial Seller ToCreateEntity(SellerCreateDTO dto);
    }
}
