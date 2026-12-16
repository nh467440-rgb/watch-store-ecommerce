using System.ComponentModel.DataAnnotations;

namespace webBanHang.Models.Entities
{
    public class ProductAttribute
    {
        [Key]
        public int AttributeId { get; set; }

        public string AttributeName { get; set; } = string.Empty;

        public List<ProductAttributeValue> Values { get; set; } = new();
    }
}