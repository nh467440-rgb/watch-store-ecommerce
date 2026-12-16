using System.ComponentModel.DataAnnotations.Schema;

namespace webBanHang.Models.Entities
{
    public class ProductVariantValue
    {
        public int VariantId { get; set; }
        public ProductVariant? Variant { get; set; }

        public int ValueId { get; set; }
        public ProductAttributeValue? Value { get; set; }
    }
}