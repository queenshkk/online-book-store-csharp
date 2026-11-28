namespace OnlineBookStore.Application.DTOs
{
    public record BookDTO(int Id, int AuthorId, int SubjectId, string Title, string Isbn, int PageCount, int StockQuantity, decimal Price, int PublishYear)
    {
    }

    public record BookCreateDTO(int AuthorId, int SubjectId, string Title, string Isbn, int PageCount, int StockQuantity, decimal Price, int PublishYear)
    {
    }
    
}
