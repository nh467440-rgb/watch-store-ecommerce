using webBanHang.Models.Entities;
namespace webBanHang.Models
{
    public class ProductByCategoryViewModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";   // tránh warning
        public List<Product> Products { get; set; } = new();
    }
}
