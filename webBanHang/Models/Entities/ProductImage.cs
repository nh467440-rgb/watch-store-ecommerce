using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webBanHang.Models.Entities
{
    public class ProductImage
    {
        [Key]
        public int ImageId { get; set; }

        [Required]
        public int ProductId { get; set; }

        public string ImageUrl { get; set; }

        [ForeignKey("ProductId")]
        public Product Product { get; set; }
    }
}