namespace OnlineBookStore.Application.DTOs
{
    public record ClientDTO(int Id, string LastName, string FirstName, string Email, string Address, string PostalCode, string City, string Country, string? PhoneNumber)
    {
    }

    public record ClientCreateDTO(string LastName, string FirstName, string Email, string Address, string PostalCode, string City, string Country, string? PhoneNumber)
    {
    }
}
