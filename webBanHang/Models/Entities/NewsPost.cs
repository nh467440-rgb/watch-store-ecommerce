using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webBanHang.Models.Entities
{
    public class NewsPost
    {
        public int Id { get; set; }

        [Required]
        [StringLength(250)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(260)]
        public string Slug { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Summary { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Thumbnail { get; set; }

        public int NewsSectionId { get; set; }

        [ForeignKey(nameof(NewsSectionId))]
        public virtual NewsSection? NewsSection { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "draft";
        // draft, published, scheduled, hidden

        public bool IsVisible { get; set; } = true;

        public DateTime? PublishedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public string? CreatedByUserId { get; set; }
        public string? UpdatedByUserId { get; set; }

        [ForeignKey(nameof(CreatedByUserId))]
        public virtual ApplicationUser? CreatedByUser { get; set; }

        [ForeignKey(nameof(UpdatedByUserId))]
        public virtual ApplicationUser? UpdatedByUser { get; set; }

        public virtual ICollection<NewsPostTag> NewsPostTags { get; set; } = new List<NewsPostTag>();
    }
}