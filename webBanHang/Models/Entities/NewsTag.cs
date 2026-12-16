using System.ComponentModel.DataAnnotations;

namespace webBanHang.Models.Entities
{
    public class NewsTag
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên thẻ không được để trống")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Slug không được để trống")]
        [StringLength(120)]
        public string Slug { get; set; } = string.Empty;

        public virtual ICollection<NewsPostTag> NewsPostTags { get; set; } = new List<NewsPostTag>();
    }
}