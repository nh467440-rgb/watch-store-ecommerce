using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using webBanHang.Models.Entities;

namespace webBanHang.Models.ViewModels
{
    public class AboutPageAdminViewModel
    {
        public int AboutPageId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề lớn")]
        [Display(Name = "Tiêu đề lớn")]
        public string MainTitle { get; set; } = string.Empty;

        [Display(Name = "Tiêu đề nhỏ")]
        public string? SubTitle { get; set; }

        [Display(Name = "Nội dung giới thiệu")]
        public string? Content { get; set; }

        [Display(Name = "Hiển thị trang giới thiệu")]
        public bool IsActive { get; set; } = true;

        public List<IFormFile>? ImageFiles { get; set; }

        public List<AboutPageImage> ExistingImages { get; set; } = new List<AboutPageImage>();
    }
}