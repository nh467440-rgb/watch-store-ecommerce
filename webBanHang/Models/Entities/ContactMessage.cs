using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webBanHang.Models.Entities
{
    public class ContactMessage
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(5000)]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsRead { get; set; } = false;
        public DateTime? ReadAt { get; set; }

        public string? ReadByUserId { get; set; }

        [ForeignKey(nameof(ReadByUserId))]
        public virtual ApplicationUser? ReadByUser { get; set; }

        public string? Reply { get; set; }

        public bool IsReplied { get; set; } = false;

        public DateTime? RepliedAt { get; set; }

        public string? RepliedByUserId { get; set; }

        [ForeignKey(nameof(RepliedByUserId))]
        public virtual ApplicationUser? RepliedByUser { get; set; }
    }
}