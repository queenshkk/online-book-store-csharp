using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Application.Services;

namespace OnlineBookStore.Presentation.Controllers
{
    [Route("api/authors")]
    [ApiController]
    public class AuthorController(AuthorService authorService) : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<AuthorDTO>> GetAllAuthors()
        {
            var authors = authorService.GetAllAuthors();

            return Ok(authors);
        }

        [HttpGet("{id}")]
        public ActionResult<AuthorDTO> GetAuthorById(int id)
        {
            var author = authorService.GetAuthorById(id);

            if (author == null)
            {
                return NotFound();
            }

            return Ok(author);
        }

        [HttpPost]
        public ActionResult<AuthorDTO> CreateAuthor([FromBody] AuthorCreateDTO authorCreateDto)
        {
            if (!authorService.IsValidAuthor(authorCreateDto))
            {
                return BadRequest();
            }

            var createdAuthor = authorService.CreateAuthor(authorCreateDto);

            return CreatedAtAction(nameof(GetAuthorById), new { id = createdAuthor.Id }, createdAuthor);
        }

        [HttpPut("{id}")]
        public ActionResult UpdateAuthor(int id, [FromBody] AuthorCreateDTO authorCreateDto)
        {
            if (!authorService.IsValidAuthor(authorCreateDto))
            {
                return BadRequest();
            }

            var updated = authorService.UpdateAuthor(id, authorCreateDto);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpGet("{id}/books")]
        public ActionResult<List<BookDTO>> GetBooksByAuthorId(int id)
        {
            var books = authorService.GetBooksByAuthorId(id);

            if (books == null)
            {
                return NotFound();
            }

            return Ok(books);
        }
    }
}

