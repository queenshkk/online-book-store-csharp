namespace OnlineBookStore.Domain.Entities
{
    public class Caddy
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public decimal Amount { get; set; }
        public bool Payed { get; set; } = false;

        public Client Client { get; set; } = null!;

        public List<CaddyItem> CaddyItems { get; set; } = new List<CaddyItem>();
    }
}
