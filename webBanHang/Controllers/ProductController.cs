using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Security.Claims;
using System.Text;
using webBanHang.Data;
using webBanHang.Models;
using webBanHang.Models.Entities;
using webBanHang.Models.ViewModels;

namespace webBanHang.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ==============================
        // DANH SÁCH SẢN PHẨM
        // ==============================
        [HttpGet]
        public IActionResult Index(int? categoryId, string? sort, string? filter, string? keyword)
        {
            var validStatuses = new[]
            {
                "Completed",
                "Delivered",
                "Hoàn thành",
                "Đã giao"
            };

            var now = DateTime.Now;

            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Discounts)
                .Include(p => p.ProductVariants.Where(v => v.IsActive))
                    .ThenInclude(v => v.VariantValues)
                        .ThenInclude(vv => vv.Value)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter) && filter.Equals("discount", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p => p.Discounts.Any(d =>
                    d.IsActive &&
                    d.StartDate <= now &&
                    d.EndDate >= now));
            }

            var productList = query.ToList();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();
                var normalizedKeyword = NormalizeText(keyword);

                productList = productList
                    .Where(p =>
                        (!string.IsNullOrWhiteSpace(p.Name) &&
                         (p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                          NormalizeText(p.Name).Contains(normalizedKeyword)))
                        ||
                        (!string.IsNullOrWhiteSpace(p.Description) &&
                         (p.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                          NormalizeText(p.Description).Contains(normalizedKeyword)))
                    )
                    .ToList();
            }

            var bestSellerMap = _context.OrderDetails
                .Where(od => validStatuses.Contains(od.Order.Status))
                .GroupBy(od => od.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    TotalSold = g.Sum(x => x.Quantity)
                })
                .ToDictionary(x => x.ProductId, x => x.TotalSold);

            decimal GetEffectivePrice(Product product)
            {
                var activeDiscount = product.Discounts?
                    .Where(d => d.IsActive && d.StartDate <= now && d.EndDate >= now)
                    .OrderByDescending(d => d.DiscountId)
                    .FirstOrDefault();

                if (activeDiscount == null)
                    return product.Price;

                if (string.Equals(activeDiscount.DiscountType, "Percent", StringComparison.OrdinalIgnoreCase))
                    return product.Price - (product.Price * activeDiscount.DiscountValue / 100);

                return Math.Max(0, product.Price - activeDiscount.DiscountValue);
            }

            if (!string.IsNullOrWhiteSpace(sort) && sort.Equals("bestseller", StringComparison.OrdinalIgnoreCase))
            {
                productList = productList
                    .Where(p => bestSellerMap.ContainsKey(p.ProductId) && bestSellerMap[p.ProductId] > 0)
                    .OrderByDescending(p => bestSellerMap[p.ProductId])
                    .ThenByDescending(p => CalculateSearchScore(p, keyword))
                    .ThenBy(p => p.Category != null ? p.Category.CategoryName : "")
                    .ThenBy(p => p.Name)
                    .ToList();
            }
            else if (!string.IsNullOrWhiteSpace(sort) && sort.Equals("price_desc", StringComparison.OrdinalIgnoreCase))
            {
                productList = productList
                    .OrderByDescending(p => GetEffectivePrice(p))
                    .ThenByDescending(p => CalculateSearchScore(p, keyword))
                    .ThenBy(p => p.Category != null ? p.Category.CategoryName : "")
                    .ThenBy(p => p.Name)
                    .ToList();
            }
            else if (!string.IsNullOrWhiteSpace(sort) && sort.Equals("price_asc", StringComparison.OrdinalIgnoreCase))
            {
                productList = productList
                    .OrderBy(p => GetEffectivePrice(p))
                    .ThenByDescending(p => CalculateSearchScore(p, keyword))
                    .ThenBy(p => p.Category != null ? p.Category.CategoryName : "")
                    .ThenBy(p => p.Name)
                    .ToList();
            }
            else
            {
                productList = productList
                    .OrderByDescending(p => CalculateSearchScore(p, keyword))
                    .ThenBy(p => p.Category != null ? p.Category.CategoryName : "")
                    .ThenBy(p => p.Name)
                    .ToList();
            }

            var grouped = productList
                .GroupBy(p => new
                {
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : "Chưa phân loại"
                })
                .OrderBy(g => g.Key.CategoryName)
                .Select(g => new CategoryProductGroupViewModel
                {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.CategoryName,
                    Products = g.ToList()
                })
                .ToList();

            var vm = new ProductListPageViewModel
            {
                Keyword = keyword,
                Sort = sort,
                Filter = filter,
                CategoryId = categoryId,
                CategoryGroups = grouped,
                Categories = _context.Categories
                    .OrderBy(c => c.CategoryName)
                    .ToList()
            };

            return View(vm);
        }

        // ==============================
        // CHI TIẾT SẢN PHẨM
        // ==============================
        public IActionResult Details(int id)
        {
            var product = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Reviews)
                .Include(p => p.Comments)
                .Include(p => p.Discounts)
                .Include(p => p.ProductVariants.Where(v => v.IsActive))
                    .ThenInclude(v => v.VariantValues)
                        .ThenInclude(vv => vv.Value)
                            .ThenInclude(av => av.Attribute)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            bool isLoggedIn = !string.IsNullOrEmpty(userId);
            bool canReview = false;
            bool hasReviewed = false;
            bool isFavorite = false;

            if (isLoggedIn)
            {
                canReview = HasCompletedPurchase(userId!, id);
                hasReviewed = _context.ProductReviews.Any(r => r.ProductId == id && r.UserId == userId);
                isFavorite = _context.FavoriteProducts.Any(f => f.ProductId == id && f.UserId == userId);
            }

            ViewBag.IsLoggedIn = isLoggedIn;
            ViewBag.CanReview = canReview;
            ViewBag.HasReviewed = hasReviewed;
            ViewBag.IsFavorite = isFavorite;

            return View(product);
        }

        private bool HasCompletedPurchase(string userId, int productId)
        {
            return _context.OrderDetails
                .Include(x => x.Order)
                .Any(x =>
                    x.ProductId == productId &&
                    x.Order.UserId == userId &&
                    (
                        x.Order.Status == "Completed" ||
                        x.Order.Status == "Delivered" ||
                        x.Order.Status == "Hoàn thành" ||
                        x.Order.Status == "Đã giao"
                    ));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddReview(int productId, int rating, string comment)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.Identity?.Name ?? "Khách";

            if (string.IsNullOrEmpty(userId))
            {
                TempData["ReviewError"] = "❌ Bạn cần đăng nhập để đánh giá.";
                return RedirectToAction("Details", new { id = productId });
            }

            var product = _context.Products.FirstOrDefault(p => p.ProductId == productId);
            if (product == null)
                return NotFound();

            if (!HasCompletedPurchase(userId, productId))
            {
                TempData["ReviewError"] = "❌ Chỉ khách đã mua và nhận hàng mới được đánh giá sản phẩm.";
                return RedirectToAction("Details", new { id = productId });
            }

            if (rating < 1 || rating > 5)
            {
                TempData["ReviewError"] = "❌ Số sao phải từ 1 đến 5.";
                return RedirectToAction("Details", new { id = productId });
            }

            if (string.IsNullOrWhiteSpace(comment))
            {
                TempData["ReviewError"] = "❌ Vui lòng nhập nội dung đánh giá.";
                return RedirectToAction("Details", new { id = productId });
            }

            var existingReview = _context.ProductReviews
                .FirstOrDefault(r => r.ProductId == productId && r.UserId == userId);

            if (existingReview != null)
            {
                existingReview.Rating = rating;
                existingReview.Comment = comment.Trim();
                existingReview.UpdatedAt = DateTime.Now;
            }
            else
            {
                _context.ProductReviews.Add(new ProductReview
                {
                    ProductId = productId,
                    UserId = userId,
                    UserName = userName,
                    Rating = rating,
                    Comment = comment.Trim(),
                    IsVerifiedPurchase = true,
                    CreatedAt = DateTime.Now
                });
            }

            _context.SaveChanges();

            TempData["ReviewSuccess"] = existingReview != null
                ? "✅ Cập nhật đánh giá thành công."
                : "✅ Gửi đánh giá thành công.";

            return RedirectToAction("Details", new { id = productId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddComment(int productId, string content)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.Identity?.Name ?? "Khách";

            if (string.IsNullOrEmpty(userId))
            {
                TempData["CommentError"] = "❌ Bạn cần đăng nhập để bình luận.";
                return RedirectToAction("Details", new { id = productId });
            }

            var product = _context.Products.FirstOrDefault(p => p.ProductId == productId);
            if (product == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["CommentError"] = "❌ Vui lòng nhập nội dung bình luận.";
                return RedirectToAction("Details", new { id = productId });
            }

            _context.ProductComments.Add(new ProductComment
            {
                ProductId = productId,
                UserId = userId,
                UserName = userName,
                Content = content.Trim(),
                CreatedAt = DateTime.Now
            });

            _context.SaveChanges();

            TempData["CommentSuccess"] = "✅ Gửi bình luận thành công.";
            return RedirectToAction("Details", new { id = productId });
        }

        public IActionResult Create()
        {
            LoadViewBag();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(
            Product product,
            List<IFormFile> imageFiles,
            List<int> selectedValues,
            List<VariantInputModel> variants)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    LoadViewBag();
                    return View(product);
                }

                if (variants != null && variants.Any())
                {
                    product.Quantity = variants.Sum(v => v.StockQuantity);
                }

                product.ImageUrl = "/HinhAnh/no-image.png";
                _context.Products.Add(product);
                _context.SaveChanges();

                var existingProduct = product;

                if (variants != null && variants.Any())
                {
                    foreach (var v in variants)
                    {
                        if (v.ValueIds == null || !v.ValueIds.Any())
                            continue;

                        decimal extraPrice = 0;

                        var values = _context.ProductAttributeValues
                            .Where(x => v.ValueIds.Contains(x.ValueId))
                            .ToList();

                        foreach (var val in values)
                        {
                            extraPrice += val.DefaultPrice;
                        }

                        var variant = new ProductVariant
                        {
                            ProductId = existingProduct.ProductId,
                            Price = existingProduct.Price + extraPrice,
                            SKU = v.SKU,
                            StockQuantity = v.StockQuantity,
                            IsActive = true
                        };

                        _context.ProductVariants.Add(variant);

                        foreach (var valueId in v.ValueIds)
                        {
                            _context.ProductVariantValues.Add(new ProductVariantValue
                            {
                                Variant = variant,
                                ValueId = valueId
                            });
                        }
                    }

                    _context.SaveChanges();
                }
                else if (selectedValues != null && selectedValues.Any())
                {
                    var defaultVariant = new ProductVariant
                    {
                        ProductId = product.ProductId,
                        Price = product.Price,
                        StockQuantity = product.Quantity,
                        IsActive = true
                    };

                    _context.ProductVariants.Add(defaultVariant);
                    _context.SaveChanges();

                    foreach (var valueId in selectedValues)
                    {
                        _context.ProductVariantValues.Add(new ProductVariantValue
                        {
                            VariantId = defaultVariant.VariantId,
                            ValueId = valueId
                        });
                    }

                    _context.SaveChanges();
                }

                if (imageFiles != null && imageFiles.Count > 0)
                {
                    string folder = Path.Combine(_env.WebRootPath, "HinhAnh");
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    foreach (var file in imageFiles)
                    {
                        if (file.Length <= 0) continue;

                        string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                        string path = Path.Combine(folder, fileName);

                        using (var stream = new FileStream(path, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }

                        _context.ProductImages.Add(new ProductImage
                        {
                            ProductId = product.ProductId,
                            ImageUrl = "/HinhAnh/" + fileName
                        });
                    }

                    _context.SaveChanges();
                }

                TempData["Success"] = "✅ Thêm sản phẩm thành công";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                LoadViewBag();
                ModelState.AddModelError("", ex.Message);
                return View(product);
            }
        }

        private void LoadViewBag()
        {
            ViewBag.Categories = _context.Categories.ToList();

            var attributes = _context.ProductAttributes
                .Include(a => a.Values)
                .ToList();

            Console.WriteLine("===== ATTRIBUTE DEBUG =====");
            Console.WriteLine("Count = " + attributes.Count);

            foreach (var a in attributes)
            {
                Console.WriteLine($"Id={a.AttributeId} | Name={a.AttributeName} | Values={a.Values.Count}");
            }

            ViewBag.Attributes = attributes;
        }
        public IActionResult TestNoDb()
        {
            try
            {
                Console.WriteLine("🔥 TEST NO DB OK");
                return Content("✅ NO DB - OK!");
            }
            catch (Exception ex)
            {
                return Content($"❌ TEST ERROR: {ex.Message}");
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            try
            {
                var product = _context.Products
                    .Include(p => p.Images)
                    .Include(p => p.Discounts)
                    .Include(p => p.ProductVariants)
                        .ThenInclude(v => v.VariantValues)
                    .FirstOrDefault(p => p.ProductId == id);

                if (product == null)
                    return NotFound();

                if (product.Images != null && product.Images.Any())
                {
                    foreach (var img in product.Images)
                    {
                        try
                        {
                            string filePath = Path.Combine(
                                _env.WebRootPath,
                                img.ImageUrl.TrimStart('/').Replace("/", "\\")
                            );

                            if (System.IO.File.Exists(filePath))
                            {
                                System.IO.File.Delete(filePath);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Lỗi xóa file: " + ex.Message);
                        }
                    }

                    _context.ProductImages.RemoveRange(product.Images);
                }

                if (product.Discounts != null && product.Discounts.Any())
                {
                    _context.ProductDiscounts.RemoveRange(product.Discounts);
                }

                if (product.ProductVariants != null && product.ProductVariants.Any())
                {
                    foreach (var variant in product.ProductVariants)
                    {
                        if (variant.VariantValues != null && variant.VariantValues.Any())
                        {
                            _context.ProductVariantValues.RemoveRange(variant.VariantValues);
                        }
                    }

                    _context.ProductVariants.RemoveRange(product.ProductVariants);
                }

                _context.Products.Remove(product);
                _context.SaveChanges();

                TempData["Success"] = "✅ Đã xóa sản phẩm";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return Content("❌ Lỗi: " + ex.Message);
            }
        }

        public IActionResult Edit(int id)
        {
            var product = _context.Products
                .Include(p => p.Images)
                .Include(p => p.ProductVariants)
                    .ThenInclude(v => v.VariantValues!)
                        .ThenInclude(vv => vv.Value!)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.Attributes = _context.ProductAttributes
                .Include(a => a.Values)
                .ToList();

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(
            Product product,
            List<IFormFile> imageFiles,
            List<int> selectedValues,
            List<int> deletedImages,
            List<VariantInputModel> variants)
        {
            var existingProduct = _context.Products
                .Include(p => p.Images)
                .Include(p => p.ProductVariants)
                    .ThenInclude(v => v.VariantValues)
                .FirstOrDefault(p => p.ProductId == product.ProductId);

            if (existingProduct == null)
                return NotFound();

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;

            if (variants != null && variants.Any())
                existingProduct.Quantity = variants.Sum(v => v.StockQuantity);
            else
                existingProduct.Quantity = product.Quantity;

            existingProduct.Description = product.Description;
            existingProduct.CategoryId = product.CategoryId;

            if (deletedImages != null && deletedImages.Any())
            {
                var imagesToDelete = existingProduct.Images?
                    .Where(i => deletedImages.Contains(i.ImageId))
                    .ToList() ?? new List<ProductImage>();

                foreach (var img in imagesToDelete)
                {
                    string filePath = Path.Combine(
                        _env.WebRootPath,
                        img.ImageUrl.TrimStart('/').Replace("/", "\\")
                    );

                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);

                    _context.ProductImages.Remove(img);
                }
            }

            if (imageFiles != null && imageFiles.Count > 0)
            {
                string folder = Path.Combine(_env.WebRootPath, "HinhAnh");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                foreach (var file in imageFiles)
                {
                    if (file.Length <= 0) continue;

                    string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    string path = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    _context.ProductImages.Add(new ProductImage
                    {
                        ProductId = existingProduct.ProductId,
                        ImageUrl = "/HinhAnh/" + fileName
                    });
                }
            }

            var oldVariants = _context.ProductVariants
                .Include(v => v.VariantValues)
                .Where(v => v.ProductId == existingProduct.ProductId)
                .ToList();

            foreach (var v in oldVariants)
            {
                v.IsActive = false;
            }

            if (variants != null && variants.Any())
            {
                foreach (var v in variants)
                {
                    if (v.ValueIds == null || !v.ValueIds.Any())
                        continue;

                    var variant = new ProductVariant
                    {
                        ProductId = existingProduct.ProductId,
                        Price = v.Price,
                        SKU = v.SKU,
                        StockQuantity = v.StockQuantity,
                        IsActive = true
                    };

                    _context.ProductVariants.Add(variant);

                    foreach (var valueId in v.ValueIds)
                    {
                        _context.ProductVariantValues.Add(new ProductVariantValue
                        {
                            Variant = variant,
                            ValueId = valueId
                        });
                    }
                }
            }
            else if (selectedValues != null && selectedValues.Any())
            {
                var defaultVariant = new ProductVariant
                {
                    ProductId = existingProduct.ProductId,
                    Price = existingProduct.Price,
                    StockQuantity = existingProduct.Quantity,
                    IsActive = true
                };

                _context.ProductVariants.Add(defaultVariant);

                foreach (var valueId in selectedValues)
                {
                    _context.ProductVariantValues.Add(new ProductVariantValue
                    {
                        Variant = defaultVariant,
                        ValueId = valueId
                    });
                }
            }

            _context.SaveChanges();

            TempData["Success"] = "✅ Cập nhật sản phẩm thành công";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult QuickView(int id)
        {
            var product = _context.Products
                .Include(p => p.ProductVariants.Where(v => v.IsActive))
                    .ThenInclude(v => v.VariantValues)
                        .ThenInclude(vv => vv.Value)
                            .ThenInclude(v => v.Attribute)
                .Include(p => p.Images)
                .Include(p => p.Category)
                .Include(p => p.Discounts)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isFavorite = !string.IsNullOrEmpty(userId) &&
                             _context.FavoriteProducts.Any(f => f.ProductId == id && f.UserId == userId);

            ViewBag.IsFavorite = isFavorite;

            return PartialView(product);
        }

        private static string NormalizeText(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            text = text.Trim().ToLowerInvariant();
            text = text.Replace('đ', 'd').Replace('Đ', 'D');

            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }

        private static int CalculateSearchScore(Product product, string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return 0;

            var score = 0;
            var rawKeyword = keyword.Trim();
            var normalizedKeyword = NormalizeText(rawKeyword);

            var name = product.Name ?? string.Empty;
            var normalizedName = NormalizeText(name);
            var description = product.Description ?? string.Empty;
            var normalizedDescription = NormalizeText(description);

            if (string.Equals(name, rawKeyword, StringComparison.OrdinalIgnoreCase))
                score += 1000;

            if (string.Equals(normalizedName, normalizedKeyword, StringComparison.OrdinalIgnoreCase))
                score += 950;

            if (name.StartsWith(rawKeyword, StringComparison.OrdinalIgnoreCase))
                score += 700;

            if (normalizedName.StartsWith(normalizedKeyword, StringComparison.OrdinalIgnoreCase))
                score += 650;

            if (name.Contains(rawKeyword, StringComparison.OrdinalIgnoreCase))
                score += 500;

            if (normalizedName.Contains(normalizedKeyword))
                score += 450;

            if (!string.IsNullOrWhiteSpace(description))
            {
                if (description.Contains(rawKeyword, StringComparison.OrdinalIgnoreCase))
                    score += 120;

                if (normalizedDescription.Contains(normalizedKeyword))
                    score += 100;
            }

            return score;
        }
    }
}