using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace OnlineBookStore.Application.Mappers
{
    [Mapper]
    public partial class BookMapper
    {
        public partial BookDTO ToDTO(Book entity);

        public partial Book ToCreateEntity(BookCreateDTO dto);
    }
}
