using webBanHang.Models.Entities;

namespace webBanHang.Models.ViewModels
{
    public class ProductDiscountManageViewModel
    {
        public Product Product { get; set; } = null!;
        public List<ProductDiscount> Discounts { get; set; } = new();
        public ProductDiscount Input { get; set; } = new();
        public List<ProductVariant> Variants { get; set; } = new();
    }
}