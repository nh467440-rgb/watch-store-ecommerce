using webBanHang.Models.Entities;

namespace webBanHang.Models.ViewModels
{
    public class ProductListPageViewModel
    {
        public string? Keyword { get; set; }
        public string? Sort { get; set; }
        public string? Filter { get; set; }
        public int? CategoryId { get; set; }

        public List<CategoryProductGroupViewModel> CategoryGroups { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
    }

    public class CategoryProductGroupViewModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public List<Product> Products { get; set; } = new();
    }
}