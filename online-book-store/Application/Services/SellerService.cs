using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Application.Mappers;
using OnlineBookStore.Domain.Entities;
using OnlineBookStore.Infrastructure.Repositories;

namespace OnlineBookStore.Application.Services
{
    public class SellerService(SellerRepository repository, SellerMapper mapper)
    {
        public List<SellerDTO> GetAllSellers()
        {
            var sellers = repository.GetAllSellers();

            var sellerDtos = sellers.Select(s => mapper.ToDTO(s)).ToList();

            return sellerDtos;
        }

        public SellerDTO? GetSellerById(int id)
        {
            var seller = repository.GetSellerById(id);

            if (seller == null)
            {
                return null;
            }

            var sellerDto = mapper.ToDTO(seller);

            return sellerDto;
        }

        public List<SellerBookDTO>? GetBooksBySellerId(int id)
        {
            var seller = repository.GetSellerById(id);

            if (seller == null)
            {
                return null;
            }

            var bookDtos = seller.SellerItems
                .Select(si => mapper.ToBookDTO(si)).ToList();

            return bookDtos;
        }

        public string CreateSellerItem(int id, SellerItemCreateDTO dto)
        {
            var seller = repository.GetSellerById(id);

            if (seller == null)
            {
                return "NotFound";
            }

            var book = repository.GetBookById(dto.BookId);

            if (book == null)
            {
                return "BadRequest";
            }

            if (dto.QuantityStock < 0)
            {
                return "BadRequest";
            }

            if (seller.SellerItems.Any(si => si.BookId == dto.BookId))
            {
                return "Conflict";
            }

            var item = new SellerItem
            {
                SellerId = id,
                BookId = dto.BookId,
                QuantityStock = dto.QuantityStock,
                Price = book.Price
            };

            repository.CreateSellerItem(item);

            return "Created";
        }

        public bool UpdateSellerItem(int id, int bookId,
            SellerItemUpdateDTO dto)
        {
            var seller = repository.GetSellerById(id);

            if (seller == null)
            {
                return false;
            }

            var item = seller.SellerItems
                .FirstOrDefault(si => si.BookId == bookId);

            if (item == null)
            {
                return false;
            }

            item.QuantityStock = dto.QuantityStock;

            repository.UpdateSellerItem();

            return true;
        }

        public bool DeleteSellerItem(int id, int bookId)
        {
            var seller = repository.GetSellerById(id);

            if (seller == null)
            {
                return false;
            }

            var item = seller.SellerItems
                .FirstOrDefault(si => si.BookId == bookId);

            if (item == null)
            {
                return false;
            }

            repository.DeleteSellerItem(item);

            return true;
        }

        public SellerDTO CreateSeller(SellerCreateDTO dto)
        {
            var seller = mapper.ToCreateEntity(dto);

            seller.Name = seller.Name.Trim();
            seller.TVA = seller.TVA.Trim();

            var createdSeller = repository.CreateSeller(seller);
            var createdSellerDto = mapper.ToDTO(createdSeller);

            return createdSellerDto;
        }

        public bool TvaExists(string tva)
        {
            return repository.TvaExists(tva.Trim());
        }

        public bool IsValidSeller(SellerCreateDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) ||
                string.IsNullOrWhiteSpace(dto.TVA))
            {
                return false;
            }

            if (dto.Name.Trim().Length > 100 ||
                dto.TVA.Trim().Length > 30)
            {
                return false;
            }

            return true;
        }
    }
}
