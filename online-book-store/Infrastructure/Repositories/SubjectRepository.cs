using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Infrastructure.Repositories
{
    public class SubjectRepository(TodoContext context)
    {
        public List<Subject> GetAllSubjects()
        {
            return context.Subjects.ToList();
        }

        public Subject? GetSubjectById(int id)
        {
            return context.Subjects
                .Include(s => s.Books)
                .FirstOrDefault(s => s.Id == id);
        }
    }
}

