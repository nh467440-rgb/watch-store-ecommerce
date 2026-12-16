using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using webBanHang.Models;

namespace webBanHang.Models.Entities
{
    public class OrderDetail
    {
        [Key]
        public int OrderDetailId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Số lượng không được để trống")]
        [Range(1, 1000, ErrorMessage = "Số lượng phải >= 1")]
        public int Quantity { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        
        // Khóa ngoại
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        // Nếu có bảng Product
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
    }
}