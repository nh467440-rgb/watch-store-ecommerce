using webBanHang.Models.Entities;

namespace webBanHang.Models.ViewModels
{
    public class HomeIndexViewModel
    {
        public List<Banner> Banners { get; set; } = new();
        public List<TopCategoryViewModel> TopCategories { get; set; } = new();
        public List<Product> BestSellingProducts { get; set; } = new();
        public List<DiscountProductViewModel> DiscountProducts { get; set; } = new();
        public List<Product> LatestProducts { get; set; } = new();
        public List<HomeNewsPostViewModel> LatestNews { get; set; } = new();
    }
}