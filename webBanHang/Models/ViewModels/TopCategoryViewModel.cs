namespace webBanHang.Models.ViewModels
{
    public class TopCategoryViewModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int TotalSold { get; set; }
    }
}