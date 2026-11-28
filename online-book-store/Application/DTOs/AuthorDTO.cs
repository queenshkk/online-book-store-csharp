namespace OnlineBookStore.Application.DTOs
{
    public record AuthorDTO(int Id, string LastName, string FirstName, DateTime BirthDate)
    {
    }

    public record AuthorCreateDTO(string LastName, string FirstName, DateTime BirthDate)
    {
    }
}
