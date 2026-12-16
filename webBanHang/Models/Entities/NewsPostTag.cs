namespace webBanHang.Models.Entities
{
    public class NewsPostTag
    {
        public int NewsPostId { get; set; }
        public virtual NewsPost? NewsPost { get; set; }

        public int NewsTagId { get; set; }
        public virtual NewsTag? NewsTag { get; set; }
    }
}