using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace OnlineBookStore.Application.Mappers
{
    [Mapper]
    public partial class SubjectMapper
    {
        public partial SubjectDTO ToDTO(Subject entity);

    }
}
