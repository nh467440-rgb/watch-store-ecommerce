using webBanHang.Models.Entities;

namespace webBanHang.Models
{
    public class CartItem
    {
        public Product Product { get; set; } = null!;

        public ProductVariant? Variant { get; set; }

        public int Quantity { get; set; }

        // 🔥 Giá 1 sản phẩm (ưu tiên variant)
        public decimal Price =>
            Variant != null ? Variant.Price : Product.Price;

        // 🔥 Tổng tiền dòng
        public decimal TotalPrice => Price * Quantity;
    }
}