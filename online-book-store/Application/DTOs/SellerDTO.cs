namespace OnlineBookStore.Application.DTOs
{
    public record SellerDTO(int Id, string Name, string TVA)
    {
    }

    public record SellerBookDTO(int BookId, string Title, int QuantityStock, decimal Price)
    {
    }

    public record BookSellerDTO(int SellerId, string Name, int QuantityStock, decimal Price)
    {
    }

    public record SellerItemCreateDTO(int BookId, int QuantityStock)
    {
    }

    public record SellerItemUpdateDTO(int QuantityStock)
    {
    }

    public record SellerCreateDTO(string Name, string TVA)
    {
    }
}
