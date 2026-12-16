using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webBanHang.Models.Entities
{
    public class FavoriteProduct
    {
        [Key]
        public int FavoriteProductId { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        [ForeignKey(nameof(Product))]
        public int ProductId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual Product Product { get; set; } = null!;
    }
}