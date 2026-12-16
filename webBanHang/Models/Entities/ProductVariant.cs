using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webBanHang.Models.Entities
{
    public class ProductVariant
    {
        [Key]
        public int VariantId { get; set; }

        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }

        public decimal Price { get; set; }               // ← GIÁ RIÊNG CHO TỔ HỢP
        public string? SKU { get; set; }
        public int StockQuantity { get; set; } = 0;
        public bool IsActive { get; set; } = true;

        // Một variant có nhiều Value (Màu + Size + ...)
        public ICollection<ProductVariantValue> VariantValues { get; set; }
            = new List<ProductVariantValue>();
    }
}