namespace OnlineBookStore.Domain.Entities
{
    /*id : int, clé primaire et numéro de client.
    nom : string, obligatoire, maximum 50 caractères.
    prénom : string, obligatoire, maximum 50 caractères.
    email : string, obligatoire et unique, maximum 254 caractères, format valide.
    adresse : string, obligatoire, maximum 200 caractères.
    code_postal : string, obligatoire, maximum 20 caractères.
    ville : string, obligatoire, maximum 100 caractères.
    pays : string, obligatoire, maximum 100 caractères.
    telephone : string, facultatif, maximum 30 caractères.
    */
    public class Client
    {
        public int Id { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }

        public List<Caddy> Caddies { get; set; } = new List<Caddy>();
    }
}
