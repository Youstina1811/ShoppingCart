namespace ShoppingCartAPI.Models
{
    public class Discount
    {
        // Implement this class based on the specific exam requirement
        public int Id { get; set; }
        public string Code { get; set; }
        public decimal Percentage { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
