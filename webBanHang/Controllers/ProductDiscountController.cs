using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;
using webBanHang.Models.Entities;
using webBanHang.Models.ViewModels;

namespace webBanHang.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductDiscountController : Controller
    {
        private readonly AppDbContext _context;

        public ProductDiscountController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Manage(int productId)
        {
            var product = _context.Products
                .Include(p => p.Images)
                .Include(p => p.ProductVariants.Where(v => v.IsActive))
                    .ThenInclude(v => v.VariantValues)
                        .ThenInclude(vv => vv.Value)
                .FirstOrDefault(p => p.ProductId == productId);

            if (product == null)
                return NotFound();

            var discounts = _context.ProductDiscounts
                .Where(d => d.ProductId == productId)
                .Include(d => d.Variant)
                    .ThenInclude(v => v!.VariantValues)
                        .ThenInclude(vv => vv.Value)
                .OrderByDescending(d => d.DiscountId)
                .ToList();

            var vm = new ProductDiscountManageViewModel
            {
                Product = product,
                Discounts = discounts,
                Variants = product.ProductVariants.Where(v => v.IsActive).ToList(),
                Input = new ProductDiscount
                {
                    ProductId = productId,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(7),
                    DiscountType = "Percent",
                    IsActive = true
                }
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProductDiscount input)
        {
            var product = _context.Products
                .Include(p => p.ProductVariants.Where(v => v.IsActive))
                .FirstOrDefault(p => p.ProductId == input.ProductId);

            if (product == null)
                return NotFound();

            ValidateDiscount(input, product);

            if (!ModelState.IsValid)
            {
                var vm = new ProductDiscountManageViewModel
                {
                    Product = product,
                    Discounts = _context.ProductDiscounts
                        .Where(d => d.ProductId == input.ProductId)
                        .Include(d => d.Variant)
                            .ThenInclude(v => v!.VariantValues)
                                .ThenInclude(vv => vv.Value)
                        .OrderByDescending(d => d.DiscountId)
                        .ToList(),
                    Variants = product.ProductVariants.Where(v => v.IsActive).ToList(),
                    Input = input
                };

                return View("Manage", vm);
            }

            _context.ProductDiscounts.Add(input);
            _context.SaveChanges();

            TempData["Success"] = "✅ Thêm giảm giá thành công.";
            return RedirectToAction("Manage", new { productId = input.ProductId });
        }

        public IActionResult Edit(int id)
        {
            var discount = _context.ProductDiscounts
                .Include(d => d.Product)
                    .ThenInclude(p => p!.ProductVariants.Where(v => v.IsActive))
                .FirstOrDefault(d => d.DiscountId == id);

            if (discount == null)
                return NotFound();

            ViewBag.Variants = discount.Product?.ProductVariants.Where(v => v.IsActive).ToList() ?? new List<ProductVariant>();
            return View(discount);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ProductDiscount model)
        {
            var existing = _context.ProductDiscounts
                .Include(d => d.Product)
                    .ThenInclude(p => p!.ProductVariants.Where(v => v.IsActive))
                .FirstOrDefault(d => d.DiscountId == model.DiscountId);

            if (existing == null)
                return NotFound();

            ValidateDiscount(model, existing.Product!);

            if (!ModelState.IsValid)
            {
                ViewBag.Variants = existing.Product?.ProductVariants.Where(v => v.IsActive).ToList() ?? new List<ProductVariant>();
                return View(model);
            }

            existing.VariantId = model.VariantId;
            existing.DiscountType = model.DiscountType;
            existing.DiscountValue = model.DiscountValue;
            existing.StartDate = model.StartDate;
            existing.EndDate = model.EndDate;
            existing.IsActive = model.IsActive;

            _context.SaveChanges();

            TempData["Success"] = "✅ Cập nhật giảm giá thành công.";
            return RedirectToAction("Manage", new { productId = existing.ProductId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var discount = _context.ProductDiscounts.FirstOrDefault(d => d.DiscountId == id);
            if (discount == null)
                return NotFound();

            int productId = discount.ProductId;

            _context.ProductDiscounts.Remove(discount);
            _context.SaveChanges();

            TempData["Success"] = "✅ Xóa giảm giá thành công.";
            return RedirectToAction("Manage", new { productId });
        }

        public IActionResult Discounted(string? status, string? type, string? keyword)
        {
            var now = DateTime.Now;

            var query = _context.ProductDiscounts
                .Include(d => d.Product)
                    .ThenInclude(p => p!.Images)
                .Include(d => d.Product)
                    .ThenInclude(p => p!.Category)
                .Include(d => d.Variant)
                    .ThenInclude(v => v!.VariantValues)
                        .ThenInclude(vv => vv.Value)
                .AsQueryable();

            // Lọc theo từ khóa tên sản phẩm
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(d => d.Product != null && d.Product.Name.Contains(keyword));
            }

            // Lọc theo loại áp dụng
            if (!string.IsNullOrWhiteSpace(type))
            {
                if (type == "product")
                {
                    query = query.Where(d => d.VariantId == null);
                }
                else if (type == "variant")
                {
                    query = query.Where(d => d.VariantId != null);
                }
            }

            // Lọc theo trạng thái
            if (!string.IsNullOrWhiteSpace(status))
            {
                switch (status)
                {
                    case "running":
                        query = query.Where(d => d.IsActive && d.StartDate <= now && d.EndDate >= now);
                        break;

                    case "upcoming":
                        query = query.Where(d => d.IsActive && d.StartDate > now);
                        break;

                    case "expired":
                        query = query.Where(d => d.IsActive && d.EndDate < now);
                        break;

                    case "inactive":
                        query = query.Where(d => !d.IsActive);
                        break;

                    case "all":
                    default:
                        break;
                }
            }

            var discounts = query
                .OrderByDescending(d => d.DiscountId)
                .ToList();

            ViewBag.Status = status ?? "all";
            ViewBag.Type = type ?? "";
            ViewBag.Keyword = keyword ?? "";

            return View(discounts);
        }

        private void ValidateDiscount(ProductDiscount input, Product product)
        {
            if (input.StartDate > input.EndDate)
            {
                ModelState.AddModelError(nameof(input.EndDate), "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu.");
            }

            decimal originalPrice = product.Price;

            if (input.VariantId.HasValue)
            {
                var variant = product.ProductVariants.FirstOrDefault(v => v.VariantId == input.VariantId.Value && v.IsActive);
                if (variant == null)
                {
                    ModelState.AddModelError(nameof(input.VariantId), "Biến thể không tồn tại hoặc đã bị vô hiệu hóa.");
                    return;
                }
                originalPrice = variant.Price;
            }

            if (input.DiscountType == "Percent")
            {
                if (input.DiscountValue <= 0 || input.DiscountValue > 100)
                {
                    ModelState.AddModelError(nameof(input.DiscountValue), "Giảm theo % phải từ 0 đến 100.");
                }
            }
            else if (input.DiscountType == "FixedPrice")
            {
                if (input.DiscountValue < 0)
                {
                    ModelState.AddModelError(nameof(input.DiscountValue), "Giá sau giảm không được âm.");
                }

                if (input.DiscountValue >= originalPrice)
                {
                    ModelState.AddModelError(nameof(input.DiscountValue), "Giá sau giảm phải nhỏ hơn giá hiện tại.");
                }
            }
            else
            {
                ModelState.AddModelError(nameof(input.DiscountType), "Kiểu giảm giá không hợp lệ.");
            }
        }
    }
}