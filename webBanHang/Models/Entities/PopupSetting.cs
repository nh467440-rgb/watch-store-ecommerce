using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webBanHang.Models.Entities
{
    public class PopupSetting
    {
        [Key]
        public int PopupSettingId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề popup")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [StringLength(100)]
        public string? ButtonText { get; set; } = "Liên hệ ngay";

        [StringLength(300)]
        public string? ButtonLink { get; set; } = "/Contact";

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public string? CreatedByUserId { get; set; }
        public string? UpdatedByUserId { get; set; }

        [ForeignKey(nameof(CreatedByUserId))]
        public virtual ApplicationUser? CreatedByUser { get; set; }

        [ForeignKey(nameof(UpdatedByUserId))]
        public virtual ApplicationUser? UpdatedByUser { get; set; }
    }
}