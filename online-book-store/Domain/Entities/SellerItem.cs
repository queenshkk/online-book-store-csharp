namespace OnlineBookStore.Domain.Entities
{
    public class SellerItem
    {
        public int SellerId { get; set; }
        public int BookId { get; set; }
        public int QuantityStock { get; set; }
        public decimal Price { get; set; }

        public Seller Seller { get; set; } = null!;
        public Book Book { get; set; } = null!;
    }
}
