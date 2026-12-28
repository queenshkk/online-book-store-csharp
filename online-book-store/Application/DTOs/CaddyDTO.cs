namespace OnlineBookStore.Application.DTOs
{
    public record CaddyDTO(int Id, int ClientId, DateTime Date, decimal Amount, bool Payed)
    {
    }

    public record CaddyItemDTO(int Id, int BookId, string Title, int Quantity, decimal Price)
    {
    }

    public record CaddyDetailDTO(int Id, int ClientId, DateTime Date, decimal Amount, bool Payed, List<CaddyItemDTO> Items)
    {
    }

    public record CaddyItemCreateDTO(int BookId, int Quantity)
    {
    }

    public record CaddyItemUpdateDTO(int Quantity)
    {
    }

    public record CaddyCreateDTO(int ClientId)
    {
    }
}
