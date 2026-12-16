namespace webBanHang.Models.ViewModels
{
    public class HomeNewsPostViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public string? Thumbnail { get; set; }
        public DateTime? PublishedAt { get; set; }
        public string? NewsSectionName { get; set; }
    }
}