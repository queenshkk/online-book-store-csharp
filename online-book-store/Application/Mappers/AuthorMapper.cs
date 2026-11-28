using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace OnlineBookStore.Application.Mappers
{
    [Mapper]
    public partial class AuthorMapper
    {
        public partial AuthorDTO ToDTO(Author entity);
        public partial Author ToCreateEntity(AuthorCreateDTO dto);

    }
}
