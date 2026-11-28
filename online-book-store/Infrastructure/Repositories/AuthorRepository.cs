using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Infrastructure.Repositories
{
    public class AuthorRepository(TodoContext context)
    {
        public List<Author> GetAllAuthors()
        {
            return context.Authors.ToList();
        }

        public Author? GetAuthorById(int id)
        {
            return context.Authors
                .Include(a => a.Books)
                .FirstOrDefault(u => u.Id == id);
        }

        public Author CreateAuthor(Author author)
        {
            var createdAuthor=context.Authors.Add(author);

            context.SaveChanges();

            return createdAuthor.Entity;
        }

        public void UpdateAuthor()
        {
            context.SaveChanges();
        }
    }
}
