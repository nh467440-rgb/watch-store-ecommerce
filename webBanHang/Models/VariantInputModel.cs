namespace webBanHang.Models
{
    public class VariantInputModel
    {
        public decimal Price { get; set; }
        public string? SKU { get; set; }
        public int StockQuantity { get; set; }
        public List<int> ValueIds { get; set; } = new List<int>();
    }
}