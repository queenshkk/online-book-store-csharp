using OnlineBookStore.Domain.Entities;
using System.Globalization;

namespace OnlineBookStore.Infrastructure;

public static class SeedData
{
    public static void Initialize(TodoContext context)
    {
        if (context.Subjects.Any())
        {
            return;
        }

        PopulateSubjects(context);
        PopulateAuthors(context);
        PopulateClients(context);
        PopulateSellers(context);
        PopulateBooks(context);
        PopulateCaddies(context);
        PopulateCaddyItems(context);
        PopulateSellerItems(context);
    }

    private static void PopulateSubjects(TodoContext context)
    {
        if (context.Subjects.Any())
        {
            return;
        }

        var subjects = ReadCsv("Data/subjects.csv")
            .Select(values => new Subject
            {
                Name = values[1]
            })
            .ToList();

        context.Subjects.AddRange(subjects);
        context.SaveChanges();
    }

    private static void PopulateAuthors(TodoContext context)
    {
        if (context.Authors.Any())
        {
            return;
        }

        var authors = ReadCsv("Data/authors.csv")
            .Select(values => new Author
            {
                LastName = values[1],
                FirstName = values[2],
                BirthDate = DateTime.Parse(values[3])
            })
            .ToList();

        context.Authors.AddRange(authors);
        context.SaveChanges();
    }

    private static void PopulateClients(TodoContext context)
    {
        if (context.Clients.Any())
        {
            return;
        }

        var clients = ReadCsv("Data/clients.csv")
            .Select(values => new Client
            {
                LastName = values[1],
                FirstName = values[2],
                Email = values[3],
                Address = values[4],
                PostalCode = values[5],
                City = values[6],
                Country = values[7],
                PhoneNumber = string.IsNullOrWhiteSpace(values[8]) ? null : values[8]
            })
            .ToList();

        context.Clients.AddRange(clients);
        context.SaveChanges();
    }

    private static void PopulateSellers(TodoContext context)
    {
        if (context.Sellers.Any())
        {
            return;
        }

        var sellers = ReadCsv("Data/sellers.csv")
            .Select(values => new Seller
            {
                Name = values[1],
                TVA = values[2]
            })
            .ToList();

        context.Sellers.AddRange(sellers);
        context.SaveChanges();
    }

    private static void PopulateBooks(TodoContext context)
    {
        if (context.Books.Any())
        {
            return;
        }

        var authors = ReadCsv("Data/authors.csv").ToList();
        var subjects = ReadCsv("Data/subjects.csv").ToList();

        var books = ReadCsv("Data/books.csv")
            .Select(values =>
            {
                var author = authors.First(a => a[0] == values[1]);
                var subject = subjects.First(s => s[0] == values[2]);

                return new Book
                {
                    Author = context.Authors.First(a => a.LastName == author[1] && a.FirstName == author[2]),
                    Subject = context.Subjects.First(s => s.Name == subject[1]),
                    Title = values[3],
                    Isbn = values[4],
                    PageCount = int.Parse(values[5]),
                    StockQuantity = int.Parse(values[6]),
                    Price = decimal.Parse(values[7], CultureInfo.InvariantCulture),
                    PublishYear = int.Parse(values[8])
                };
            })
            .ToList();

        context.Books.AddRange(books);
        context.SaveChanges();
    }

    private static void PopulateCaddies(TodoContext context)
    {
        if (context.Caddies.Any())
        {
            return;
        }

        var clients = ReadCsv("Data/clients.csv").ToList();

        var caddies = ReadCsv("Data/caddies.csv")
            .Select(values =>
            {
                var client = clients.First(c => c[0] == values[1]);

                return new Caddy
                {
                    Client = context.Clients.First(c => c.Email == client[3]),
                    Date = DateTime.Parse(values[2]),
                    Amount = decimal.Parse(values[3], CultureInfo.InvariantCulture),
                    Payed = bool.Parse(values[4])
                };
            })
            .ToList();

        context.Caddies.AddRange(caddies);
        context.SaveChanges();
    }

    private static void PopulateCaddyItems(TodoContext context)
    {
        if (context.CaddyItems.Any())
        {
            return;
        }

        var books = ReadCsv("Data/books.csv").ToList();
        var caddies = ReadCsv("Data/caddies.csv").ToList();
        var clients = ReadCsv("Data/clients.csv").ToList();

        var caddyItems = ReadCsv("Data/caddy_items.csv")
            .Select(values =>
            {
                var caddy = caddies.First(c => c[0] == values[1]);
                var book = books.First(b => b[0] == values[2]);
                var client = clients.First(c => c[0] == caddy[1]);

                var date = DateTime.Parse(caddy[2]);

                return new CaddyItem
                {
                    Caddy = context.Caddies.First(c => c.Date == date && c.Client.Email == client[3]),
                    Book = context.Books.First(b => b.Isbn == book[4]),
                    Quantity = int.Parse(values[3])
                };
            })
            .ToList();

        context.CaddyItems.AddRange(caddyItems);
        context.SaveChanges();
    }

    private static void PopulateSellerItems(TodoContext context)
    {
        if (context.SellerItems.Any())
        {
            return;
        }

        var sellers = ReadCsv("Data/sellers.csv").ToList();
        var books = ReadCsv("Data/books.csv").ToList();

        var sellerItems = ReadCsv("Data/seller_items.csv")
            .Select(values =>
            {
                var seller = sellers.First(s => s[0] == values[0]);
                var book = books.First(b => b[0] == values[1]);

                return new SellerItem
                {
                    Seller = context.Sellers.First(s =>s.TVA == seller[2]),

                    Book = context.Books.First(b => b.Isbn == book[4]),
                    QuantityStock = int.Parse(values[2]),
                    Price = decimal.Parse(values[3], CultureInfo.InvariantCulture)
                };
            })
            .ToList();

        context.SellerItems.AddRange(sellerItems);
        context.SaveChanges();
    }
    private static IEnumerable<string[]> ReadCsv(string filePath)
    {
        var lines = File.ReadAllLines(filePath);

        return lines.Skip(1)
            .Select(line => line.Split(','));
    }

}

