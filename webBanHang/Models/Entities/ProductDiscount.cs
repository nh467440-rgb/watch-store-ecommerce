using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webBanHang.Models.Entities
{
    public class ProductDiscount
    {
        [Key]
        public int DiscountId { get; set; }

        [Required]
        public int ProductId { get; set; }

        // null = áp dụng cho toàn sản phẩm
        public int? VariantId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn kiểu giảm giá")]
        [StringLength(20)]
        public string DiscountType { get; set; } = "Percent"; // Percent | FixedPrice

        [Required(ErrorMessage = "Vui lòng nhập giá trị giảm")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá trị giảm không hợp lệ")]
        public decimal DiscountValue { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày kết thúc")]
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }

        [ForeignKey(nameof(VariantId))]
        public ProductVariant? Variant { get; set; }
    }
}