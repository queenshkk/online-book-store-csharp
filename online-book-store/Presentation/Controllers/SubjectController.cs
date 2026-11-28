using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Application.Services;

namespace OnlineBookStore.Presentation.Controllers
{
    [Route("api/subjects")]
    [ApiController]
    public class SubjectController(SubjectService subjectService) : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<SubjectDTO>> GetAllSubjects()
        {
            var subjects = subjectService.GetAllSubjects();

            return Ok(subjects);
        }

        [HttpGet("{id}")]
        public ActionResult<SubjectDTO> GetSubjectById(int id)
        {
            var subject = subjectService.GetSubjectById(id);

            if (subject == null)
            {
                return NotFound();
            }

            return Ok(subject);
        }

        [HttpGet("{id}/books")]
        public ActionResult<List<BookDTO>> GetBooksBySubjectId(int id)
        {
            var books = subjectService.GetBooksBySubjectId(id);

            if (books == null)
            {
                return NotFound();
            }

            return Ok(books);
        }
    }
}
