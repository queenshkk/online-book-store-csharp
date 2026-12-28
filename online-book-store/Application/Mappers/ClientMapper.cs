using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace OnlineBookStore.Application.Mappers
{
    [Mapper]
    public partial class ClientMapper
    {
        public partial ClientDTO ToDTO(Client entity);
        public partial Client ToCreateEntity(ClientCreateDTO dto);
    }
}
