using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Application.Services;

namespace OnlineBookStore.Presentation.Controllers
{
    [Route("api/books")]
    [ApiController]
    public class BookController(BookService bookService) : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<BookDTO>> GetAllBooks(int? authorId = null,int? subjectId = null,decimal? minPrice = null,decimal? maxPrice = null,bool? inStock = null)
        {
            if (minPrice < 0 || maxPrice < 0 ||minPrice > maxPrice)
            {
                return BadRequest();
            }

            var books = bookService.GetAllBooks(authorId, subjectId, minPrice, maxPrice, inStock);

            return Ok(books);
        }

        [HttpGet("{id}")]
        public ActionResult<BookDTO> GetBookById(int id)
        {
            var book = bookService.GetBookById(id);

            if (book == null)
            {
                return NotFound();
            }

            return Ok(book);
        }

        [HttpPost]
        public ActionResult<BookDTO> CreateBook([FromBody] BookCreateDTO dto)
        {
            if (!bookService.IsValidBook(dto))
            {
                return BadRequest();
            }

            if (bookService.IsbnExists(dto.Isbn))
            {
                return Conflict();
            }

            var createdBook = bookService.CreateBook(dto);

            return CreatedAtAction(nameof(GetBookById),new { id = createdBook.Id }, createdBook);
        }

        [HttpPut("{id}")]
        public ActionResult UpdateBook(int id, [FromBody] BookCreateDTO dto)
        {
            if (bookService.GetBookById(id) == null)
            {
                return NotFound();
            }

            if (!bookService.IsValidBook(dto))
            {
                return BadRequest();
            }

            if (bookService.IsbnExists(dto.Isbn, id))
            {
                return Conflict();
            }

            bookService.UpdateBook(id, dto);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteBook(int id)
        {
            if (bookService.GetBookById(id) == null)
            {
                return NotFound();
            }

            if (bookService.IsBookReferenced(id))
            {
                return Conflict();
            }

            bookService.DeleteBook(id);

            return NoContent();
        }

        [HttpGet("{id}/author")]
        public ActionResult<AuthorDTO> GetAuthorByBookId(int id)
        {
            var author = bookService.GetAuthorByBookId(id);

            if (author == null)
            {
                return NotFound();
            }

            return Ok(author);
        }

        [HttpGet("{id}/subject")]
        public ActionResult<SubjectDTO> GetSubjectByBookId(int id)
        {
            var subject = bookService.GetSubjectByBookId(id);

            if (subject == null)
            {
                return NotFound();
            }

            return Ok(subject);
        }

        [HttpPut("{id}/author/{authorId}")]
        public ActionResult UpdateBookAuthor(int id, int authorId)
        {
            var updated = bookService.UpdateBookAuthor(id, authorId);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPut("{id}/subject/{subjectId}")]
        public ActionResult UpdateBookSubject(int id, int subjectId)
        {
            var updated = bookService.UpdateBookSubject(id, subjectId);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpGet("{id}/sellers")]
        public ActionResult<List<BookSellerDTO>> GetSellersByBookId(int id)
        {
            var sellers = bookService.GetSellersByBookId(id);

            if (sellers == null)
            {
                return NotFound();
            }

            return Ok(sellers);
        }

        [HttpGet("{id}/caddies")]
        public ActionResult<List<CaddyDTO>> GetCaddiesByBookId(int id)
        {
            var caddies = bookService.GetCaddiesByBookId(id);

            if (caddies == null)
            {
                return NotFound();
            }

            return Ok(caddies);
        }
    }
}

