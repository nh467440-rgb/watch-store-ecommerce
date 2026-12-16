using System.ComponentModel.DataAnnotations;

namespace webBanHang.Models.Entities
{
    public class ProductAttributeValue
    {
        [Key]
        public int ValueId { get; set; }

        public string ValueName { get; set; } = string.Empty;

        public int AttributeId { get; set; }
        public ProductAttribute? Attribute { get; set; }

        // Thêm cột giá mặc định cho giá trị này (ví dụ: màu Đỏ mặc định 450000đ)
        public decimal DefaultPrice { get; set; } = 0m;  // giá mặc định = 0 nếu không có
    }
}