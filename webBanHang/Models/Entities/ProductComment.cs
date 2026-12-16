using System;
using System.ComponentModel.DataAnnotations;

namespace webBanHang.Models.Entities
{
    public class ProductComment
    {
        [Key]
        public int CommentId { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        [Required]
        public string UserId { get; set; }

        [StringLength(100)]
        public string UserName { get; set; }

        [Required]
        [StringLength(1000)]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}