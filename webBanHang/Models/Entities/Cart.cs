using webBanHang.Models.Entities;

namespace webBanHang.Models.Entities
{
    public class Cart
    {
        public int CartId { get; set; }

        public string UserId { get; set; } = null!;

        public int ProductId { get; set; }

        public int? VariantId { get; set; }

        public int Quantity { get; set; }

        public Product Product { get; set; }
        public ProductVariant? Variant { get; set; }
    }
}