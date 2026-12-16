namespace webBanHang.Models.ViewModels
{
    public class ProductPriceViewModel
    {
        public decimal OriginalPrice { get; set; }
        public decimal FinalPrice { get; set; }
        public bool HasDiscount => FinalPrice < OriginalPrice;
        public decimal DiscountAmount => OriginalPrice - FinalPrice;
        public int DiscountPercent =>
            OriginalPrice <= 0 ? 0 : (int)Math.Round((DiscountAmount / OriginalPrice) * 100);
    }
}
