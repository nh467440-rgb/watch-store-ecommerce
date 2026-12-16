using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webBanHang.Models.Entities
{
    public class AboutPage
    {
        [Key]
        public int AboutPageId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề lớn")]
        [StringLength(200)]
        public string MainTitle { get; set; } = string.Empty;

        [StringLength(200)]
        public string? SubTitle { get; set; }

        [StringLength(5000)]
        public string? Content { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public string? CreatedByUserId { get; set; }
        public string? UpdatedByUserId { get; set; }

        [ForeignKey(nameof(CreatedByUserId))]
        public virtual ApplicationUser? CreatedByUser { get; set; }

        [ForeignKey(nameof(UpdatedByUserId))]
        public virtual ApplicationUser? UpdatedByUser { get; set; }

        public virtual ICollection<AboutPageImage> Images { get; set; } = new List<AboutPageImage>();
    }
}