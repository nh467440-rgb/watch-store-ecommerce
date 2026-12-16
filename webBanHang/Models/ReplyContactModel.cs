using System.ComponentModel.DataAnnotations;

namespace webBanHang.Models
{
    public class ReplyContactModel
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string CustomerEmail { get; set; } = string.Empty;

        public string CustomerMessage { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập nội dung phản hồi")]
        [StringLength(3000, ErrorMessage = "Nội dung phản hồi tối đa 3000 ký tự")]
        public string ReplyContent { get; set; } = string.Empty;
    }
}