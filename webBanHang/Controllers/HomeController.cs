using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;
using webBanHang.Models.ViewModels;

namespace webBanHang.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var now = DateTime.Now;

            var validStatuses = new[]
            {
                "Completed",
                "Delivered",
                "Hoàn thành",
                "Đã giao"
            };

            var topCategories = _context.OrderDetails
                .Where(od =>
                    od.Product != null &&
                    od.Product.Category != null &&
                    od.Order != null &&
                    validStatuses.Contains(od.Order.Status))
                .GroupBy(od => new
                {
                    od.Product.CategoryId,
                    od.Product.Category.CategoryName
                })
                .Select(g => new TopCategoryViewModel
                {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.CategoryName,
                    TotalSold = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalSold)
                .Take(4)
                .ToList();

            if (topCategories.Count == 0)
            {
                topCategories = _context.Categories
                    .Select(c => new TopCategoryViewModel
                    {
                        CategoryId = c.CategoryId,
                        CategoryName = c.CategoryName,
                        TotalSold = 0
                    })
                    .Take(4)
                    .ToList();
            }

            var bestSellerData = _context.OrderDetails
                .Where(od => od.Order != null && validStatuses.Contains(od.Order.Status))
                .GroupBy(od => od.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    TotalSold = g.Sum(x => x.Quantity)
                });

            var bestSellingProducts = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Discounts)
                .Include(p => p.ProductVariants.Where(v => v.IsActive))
                    .ThenInclude(v => v.VariantValues)
                        .ThenInclude(vv => vv.Value)
                .GroupJoin(
                    bestSellerData,
                    p => p.ProductId,
                    b => b.ProductId,
                    (p, b) => new
                    {
                        Product = p,
                        TotalSold = b.Select(x => x.TotalSold).FirstOrDefault()
                    })
                .Where(x => x.TotalSold > 0)
                .OrderByDescending(x => x.TotalSold)
                .ThenByDescending(x => x.Product.ProductId)
                .Take(4)
                .Select(x => x.Product)
                .ToList();

            var discountProducts = _context.ProductDiscounts
                .Include(d => d.Product)
                    .ThenInclude(p => p.Images)
                .Where(d =>
                    d.Product != null &&
                    d.VariantId == null &&
                    d.IsActive &&
                    d.StartDate <= now &&
                    d.EndDate >= now)
                .AsEnumerable()
                .GroupBy(d => d.ProductId)
                .Select(g =>
                {
                    var discount = g.OrderByDescending(x => x.DiscountId).First();
                    var product = discount.Product!;

                    decimal salePrice = product.Price;

                    if (discount.DiscountType == "Percent")
                    {
                        salePrice = product.Price - (product.Price * discount.DiscountValue / 100);
                    }
                    else if (discount.DiscountType == "FixedPrice")
                    {
                        salePrice = discount.DiscountValue;
                    }

                    if (salePrice < 0)
                    {
                        salePrice = 0;
                    }

                    var imageUrl = product.Images != null && product.Images.Count > 0
                        ? product.Images.First().ImageUrl
                        : product.ImageUrl;

                    return new DiscountProductViewModel
                    {
                        ProductId = product.ProductId,
                        Name = product.Name,
                        ImageUrl = imageUrl,
                        OriginalPrice = product.Price,
                        SalePrice = salePrice,
                        DiscountText = discount.DiscountType == "Percent"
                            ? $"-{discount.DiscountValue:N0}%"
                            : "Giá ưu đãi"
                    };
                })
                .OrderBy(x => x.SalePrice)
                .ThenBy(x => x.Name)
                .Take(4)
                .ToList();

            var latestProducts = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Discounts)
                .Include(p => p.ProductVariants.Where(v => v.IsActive))
                    .ThenInclude(v => v.VariantValues)
                        .ThenInclude(vv => vv.Value)
                .OrderByDescending(p => p.ProductId)
                .Take(8)
                .ToList();
            var latestNews = _context.NewsPosts
                .Include(x => x.NewsSection)
                .Where(x =>
                    x.IsVisible &&
                    x.Status == "published" &&
                    !string.IsNullOrEmpty(x.Slug) &&
                    (x.PublishedAt == null || x.PublishedAt <= now))
                .OrderByDescending(x => x.PublishedAt ?? x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Take(10)
                .Select(x => new HomeNewsPostViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Slug = x.Slug,
                    Summary = x.Summary,
                    Thumbnail = x.Thumbnail,
                    PublishedAt = x.PublishedAt,
                    NewsSectionName = x.NewsSection != null ? x.NewsSection.Name : null
                })
                .ToList();

            var vm = new HomeIndexViewModel
            {
                Banners = _context.Banners
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.DisplayOrder)
                    .ThenByDescending(x => x.BannerId)
                    .ToList(),
                TopCategories = topCategories,
                BestSellingProducts = bestSellingProducts,
                DiscountProducts = discountProducts,
                LatestProducts = latestProducts,
                LatestNews = latestNews
            };

            return View(vm);
        }
    }
}