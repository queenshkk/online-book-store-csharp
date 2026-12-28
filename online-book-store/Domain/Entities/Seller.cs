namespace OnlineBookStore.Domain.Entities
{
    public class Seller
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string TVA { get; set; } = string.Empty;
        
        public List<SellerItem> SellerItems { get; set; } = new List<SellerItem>();
    }
}
