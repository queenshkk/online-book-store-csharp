using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Application.Mappers;
using OnlineBookStore.Infrastructure.Repositories;

namespace OnlineBookStore.Application.Services
{
    public class AuthorService(AuthorRepository repository, AuthorMapper mapper, BookMapper bookMapper)
    {
        public List<AuthorDTO> GetAllAuthors()
        {
            var authors = repository.GetAllAuthors();

            var authorDtos = authors.Select(a => mapper.ToDTO(a)).ToList();

            return authorDtos;

        }

        public AuthorDTO? GetAuthorById(int id)
        {
            var author = repository.GetAuthorById(id);

            if (author == null)
            {
                return null;
            }

            var authorDto = mapper.ToDTO(author);

            return authorDto;

        }
        public AuthorDTO CreateAuthor(AuthorCreateDTO dto)
        {
            var author = mapper.ToCreateEntity(dto);

            author.LastName = author.LastName.Trim();
            author.FirstName = author.FirstName.Trim();

            var createdAuthor = repository.CreateAuthor(author);
            var createdAuthorDtO = mapper.ToDTO(createdAuthor);

            return createdAuthorDtO;
        }

        public bool UpdateAuthor(int id, AuthorCreateDTO dto)
        {
            var author = repository.GetAuthorById(id);

            if (author == null)
            {
                return false;
            }

            author.LastName = dto.LastName.Trim();
            author.FirstName = dto.FirstName.Trim();
            author.BirthDate = dto.BirthDate;

            repository.UpdateAuthor();

            return true;
        }

        public List<BookDTO>? GetBooksByAuthorId(int id)
        {
            var author = repository.GetAuthorById(id);

            if (author == null)
            {
                return null;
            }

            var bookDtos = author.Books.Select(b => bookMapper.ToDTO(b)).ToList();

            return bookDtos;
        }

        public bool IsValidAuthor(AuthorCreateDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.LastName) || string.IsNullOrWhiteSpace(dto.FirstName))
            {
                return false;
            }

            if (dto.LastName.Trim().Length > 50 || dto.FirstName.Trim().Length > 50)
            {
                return false;
            }

            if (dto.BirthDate == default || dto.BirthDate.Date >= DateTime.Today)
            {
                return false;
            }

            return true;
        }
    }
}
