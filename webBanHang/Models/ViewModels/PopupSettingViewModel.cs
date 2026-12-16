using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace webBanHang.Models.ViewModels
{
    public class PopupSettingViewModel
    {
        public int PopupSettingId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề popup")]
        [Display(Name = "Tiêu đề popup")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Nội dung popup")]
        public string? Description { get; set; }

        [Display(Name = "Nội dung nút")]
        public string ButtonText { get; set; } = "Liên hệ ngay";

        [Display(Name = "Link của nút")]
        public string ButtonLink { get; set; } = "/Contact";

        public string? ExistingImageUrl { get; set; }

        [Display(Name = "Ảnh popup")]
        public IFormFile? ImageFile { get; set; }

        [Display(Name = "Hiển thị popup")]
        public bool IsActive { get; set; } = true;
    }
}