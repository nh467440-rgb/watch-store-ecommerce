using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace webBanHang.Models.ViewModels
{
    public class NewsPostCreateViewModel
    {
        public int? Id { get; set; }

        [Required]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Slug")]
        public string Slug { get; set; } = string.Empty;

        [Display(Name = "Mô tả ngắn")]
        public string? Summary { get; set; }

        [Required]
        [Display(Name = "Nội dung")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Chuyên mục")]
        public int NewsSectionId { get; set; }

        [Display(Name = "Trạng thái")]
        public string Status { get; set; } = "draft";

        [Display(Name = "Hiển thị")]
        public bool IsVisible { get; set; } = true;

        [Display(Name = "Ngày đăng")]
        public DateTime? PublishedAt { get; set; }

        public IFormFile? ThumbnailFile { get; set; }

        public string? ExistingThumbnail { get; set; }

        public List<int> SelectedTagIds { get; set; } = new List<int>();
    }
}