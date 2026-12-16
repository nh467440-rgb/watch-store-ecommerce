using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webBanHang.Models.Entities
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1, double.MaxValue)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; } = 1;

        public string ImageUrl { get; set; } = "/HinhAnh/no-image.png";

        public string? Description { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        public List<ProductVariant> ProductVariants { get; set; } = new();

        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();

        public ICollection<ProductReview>? Reviews { get; set; }
        public ICollection<ProductComment>? Comments { get; set; }
        public ICollection<ProductDiscount> Discounts { get; set; } = new List<ProductDiscount>();
    }
}