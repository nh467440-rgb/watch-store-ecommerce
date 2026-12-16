namespace webBanHang.Models.ViewModels
{
    public class DiscountProductViewModel
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal OriginalPrice { get; set; }
        public decimal SalePrice { get; set; }
        public string DiscountText { get; set; } = string.Empty;
    }
}