using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Application.Mappers;
using OnlineBookStore.Infrastructure.Repositories;

namespace OnlineBookStore.Application.Services
{
    public class SubjectService(SubjectRepository repository, SubjectMapper mapper, BookMapper bookMapper)
    {
        public List<SubjectDTO> GetAllSubjects()
        {
            var subjects = repository.GetAllSubjects();

            var subjectDtos = subjects.Select(s => mapper.ToDTO(s)).ToList();

            return subjectDtos;
        }

        public SubjectDTO? GetSubjectById(int id)
        {
            var subject = repository.GetSubjectById(id);

            if (subject == null)
            {
                return null;
            }

            var subjectDto = mapper.ToDTO(subject);

            return subjectDto;
        }

        public List<BookDTO>? GetBooksBySubjectId(int id)
        {
            var subject = repository.GetSubjectById(id);

            if (subject == null)
            {
                return null;
            }


            var bookDtos = subject.Books.Select(b => bookMapper.ToDTO(b)).ToList();

            return bookDtos;
        }
    }
}

