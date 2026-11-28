using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Infrastructure.Repositories
{
    public class BookRepository(TodoContext context)
    {
        public List<Book> GetAllBooks(int? authorId, int? subjectId, decimal? minPrice, decimal? maxPrice, bool? inStock)
        {
            var query = context.Books.AsQueryable();

            if (authorId != null)
            {
                query = query.Where(b => b.AuthorId == authorId);
            }

            if (subjectId != null)
            {
                query = query.Where(b => b.SubjectId == subjectId);
            }

            if (minPrice != null)
            {
                query = query.Where(b => b.Price >= minPrice);
            }

            if (maxPrice != null)
            {
                query = query.Where(b => b.Price <= maxPrice);
            }

            if (inStock == true)
            {
                query = query.Where(b => b.StockQuantity > 0);
            }

            if (inStock == false)
            {
                query = query.Where(b => b.StockQuantity == 0);
            }

            var books = query.ToList();

            return books;
        }

        public Book? GetBookById(int id)
        {
            return context.Books.FirstOrDefault(b => b.Id == id);
        }

        public Book? GetBookDetailById(int id)
        {
            return context.Books
                .Include(b => b.Author)
                .Include(b => b.Subject)
                .Include(b => b.SellerItems)
                .ThenInclude(si => si.Seller)
                .FirstOrDefault(b => b.Id == id);
        }

        public Book CreateBook(Book book)
        {
            var createdBook = context.Books.Add(book);

            context.SaveChanges();

            return createdBook.Entity;
        }

        public void UpdateBook()
        {
            context.SaveChanges();
        }

        public void DeleteBook(Book book)
        {
            context.Books.Remove(book);
            context.SaveChanges();
        }

        public bool IsbnExists(string isbn, int id = 0)
        {
            return context.Books.Any(b => b.Isbn == isbn && b.Id != id);
        }

        public bool AuthorExists(int id)
        {
            return context.Authors.Any(a => a.Id == id);
        }

        public bool SubjectExists(int id)
        {
            return context.Subjects.Any(s => s.Id == id);
        }

        public bool IsBookReferenced(int id)
        {
            var hasCaddyItems = context.CaddyItems.Any(ci => ci.BookId == id);
            var hasSellerItems = context.SellerItems.Any(si => si.BookId == id);

            return hasCaddyItems || hasSellerItems;
        }

        public List<Caddy> GetCaddiesByBookId(int id)
        {
            var caddies = context.Caddies
                .Include(c => c.CaddyItems)
                .ThenInclude(i => i.Book)
                .Where(c => c.CaddyItems.Any(i => i.BookId == id))
                .ToList();

            return caddies;
        }
    }
}

