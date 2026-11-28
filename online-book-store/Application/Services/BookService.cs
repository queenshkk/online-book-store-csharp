using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Application.Mappers;
using OnlineBookStore.Infrastructure.Repositories;

namespace OnlineBookStore.Application.Services
{
    public class BookService(BookRepository repository, BookMapper mapper, AuthorMapper authorMapper, SubjectMapper subjectMapper, SellerMapper sellerMapper, CaddyMapper caddyMapper)
    {
        public List<BookDTO> GetAllBooks(int? authorId,int? subjectId,decimal? minPrice,decimal? maxPrice,bool? inStock)
        {
            var books = repository.GetAllBooks(authorId, subjectId, minPrice, maxPrice, inStock);

            var bookDtos = books.Select(b => mapper.ToDTO(b)).ToList();

            return bookDtos;
        }

        public BookDTO? GetBookById(int id)
        {
            var book = repository.GetBookById(id);

            if (book == null)
            {
                return null;
            }

            var bookDto = mapper.ToDTO(book);

            return bookDto;
        }

        public BookDTO CreateBook(BookCreateDTO dto)
        {
            var book = mapper.ToCreateEntity(dto);

            book.Title = book.Title.Trim();

            var createdBook = repository.CreateBook(book);
            var createdBookDTO = mapper.ToDTO(createdBook);

            return createdBookDTO;
        }

        public bool UpdateBook(int id, BookCreateDTO dto)
        {
            var book = repository.GetBookById(id);

            if (book == null)
            {
                return false;
            }

            book.AuthorId = dto.AuthorId;
            book.SubjectId = dto.SubjectId;
            book.Title = dto.Title.Trim();
            book.Isbn = dto.Isbn;
            book.PageCount = dto.PageCount;
            book.StockQuantity = dto.StockQuantity;
            book.Price = dto.Price;
            book.PublishYear = dto.PublishYear;

            repository.UpdateBook();

            return true;
        }

        public bool DeleteBook(int id)
        {
            var book = repository.GetBookById(id);

            if (book == null)
            {
                return false;
            }

            repository.DeleteBook(book);

            return true;
        }

        public AuthorDTO? GetAuthorByBookId(int id)
        {
            var book = repository.GetBookDetailById(id);

            if (book == null)
            {
                return null;
            }

            var authorDto = authorMapper.ToDTO(book.Author);

            return authorDto;
        }

        public SubjectDTO? GetSubjectByBookId(int id)
        {
            var book = repository.GetBookDetailById(id);

            if (book == null)
            {
                return null;
            }

            var subjectDto = subjectMapper.ToDTO(book.Subject);

            return subjectDto;
        }

        public bool UpdateBookAuthor(int id, int authorId)
        {
            var book = repository.GetBookById(id);

            if (book == null || !repository.AuthorExists(authorId))
            {
                return false;
            }

            book.AuthorId = authorId;

            repository.UpdateBook();

            return true;
        }

        public bool UpdateBookSubject(int id, int subjectId)
        {
            var book = repository.GetBookById(id);

            if (book == null || !repository.SubjectExists(subjectId))
            {
                return false;
            }

            book.SubjectId = subjectId;

            repository.UpdateBook();

            return true;
        }

        public bool IsbnExists(string isbn, int id = 0)
        {
            return repository.IsbnExists(isbn, id);
        }

        public bool IsBookReferenced(int id)
        {
            return repository.IsBookReferenced(id);
        }

        public bool IsValidBook(BookCreateDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title) || dto.Title.Trim().Length > 200)
            {
                return false;
            }

            if (!IsValidIsbn(dto.Isbn))
            {
                return false;
            }

            if (dto.PageCount <= 0 ||dto.StockQuantity < 0 || dto.Price <= 0 || dto.Price > 99999999.99m || decimal.Round(dto.Price, 2) != dto.Price)
            {
                return false;
            }

            if (dto.PublishYear < 1450 || dto.PublishYear > DateTime.Today.Year)
            {
                return false;
            }

            if (!repository.AuthorExists(dto.AuthorId) || !repository.SubjectExists(dto.SubjectId))
            {
                return false;
            }

            return true;
        }

        private bool IsValidIsbn(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn) ||isbn.Length != 13)
            {
                return false;
            }

            int sum = 0;

            for (int i = 0; i < isbn.Length; i++)
            {
                if (isbn[i] < '0' || isbn[i] > '9')
                {
                    return false;
                }

                int digit = int.Parse(isbn[i].ToString());

                if (i % 2 == 0)
                {
                    sum += digit;
                }
                else
                {
                    sum += digit * 3;
                }
            }

            return sum % 10 == 0;
        }

        public List<BookSellerDTO>? GetSellersByBookId(int id)
        {
            var book = repository.GetBookDetailById(id);

            if (book == null)
            {
                return null;
            }

            var sellerDtos = book.SellerItems
                .Select(si => sellerMapper.ToSellerDTO(si)).ToList();

            return sellerDtos;
        }

        public List<CaddyDTO>? GetCaddiesByBookId(int id)
        {
            var book = repository.GetBookById(id);

            if (book == null)
            {
                return null;
            }

            var caddies = repository.GetCaddiesByBookId(id);

            var caddyDtos = caddies.Select(c => caddyMapper.ToDTO(c)).ToList();

            return caddyDtos;
        }
    }
}
