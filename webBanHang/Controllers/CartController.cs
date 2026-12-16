using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;
using webBanHang.Models;
using webBanHang.Models.Entities;

namespace webBanHang.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // =============================
        // LẤY USER ID CHUẨN
        // =============================
        private async Task<string> GetUserId()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.Id ?? "guest";
        }

        // =============================
        // HIỂN THỊ GIỎ HÀNG
        // =============================
        public async Task<IActionResult> Index()
        {
            string user = await GetUserId();

            var cart = await _context.Carts
                .Include(c => c.Product)
                    .ThenInclude(p => p.Images)
                .Include(c => c.Product)
                    .ThenInclude(p => p.Discounts)
                .Include(c => c.Product)
                    .ThenInclude(p => p.ProductVariants)
                        .ThenInclude(v => v.VariantValues)
                            .ThenInclude(vv => vv.Value)
                                .ThenInclude(v => v.Attribute)
                .Include(c => c.Variant)
                    .ThenInclude(v => v!.VariantValues)
                        .ThenInclude(vv => vv.Value)
                            .ThenInclude(v => v.Attribute)
                .Where(c => c.UserId == user &&
                            (c.Variant == null || c.Variant.IsActive))
                .Select(c => new CartItem
                {
                    Product = c.Product,
                    Variant = c.Variant,
                    Quantity = c.Quantity
                })
                .ToListAsync();

            return View(cart);
        }

        // =============================
        // ADD
        // =============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int id, int? variantId, int quantity)
        {
            string user = await GetUserId();

            if (quantity <= 0)
            {
                quantity = 1;
            }

            var product = await _context.Products
                .Include(p => p.ProductVariants)
                .FirstOrDefaultAsync(x => x.ProductId == id);

            if (product == null)
                return Json(new { success = false, message = "Sản phẩm không tồn tại." });

            ProductVariant? variant = null;
            int stock;

            if (product.ProductVariants != null && product.ProductVariants.Any(v => v.IsActive))
            {
                if (!variantId.HasValue)
                {
                    return Json(new { success = false, message = "Vui lòng chọn biến thể." });
                }

                variant = await _context.ProductVariants
                    .FirstOrDefaultAsync(x => x.VariantId == variantId.Value && x.IsActive);

                if (variant == null)
                {
                    return Json(new { success = false, message = "Biến thể không tồn tại hoặc đã bị tắt." });
                }

                stock = variant.StockQuantity;
            }
            else
            {
                stock = product.Quantity;
            }

            var cartItem = await _context.Carts.FirstOrDefaultAsync(c =>
                c.UserId == user &&
                c.ProductId == id &&
                c.VariantId == variantId);

            if (cartItem != null)
            {
                if (cartItem.Quantity + quantity > stock)
                {
                    return Json(new { success = false, message = "Số lượng vượt quá tồn kho." });
                }

                cartItem.Quantity += quantity;
            }
            else
            {
                if (quantity > stock)
                {
                    return Json(new { success = false, message = "Số lượng vượt quá tồn kho." });
                }

                _context.Carts.Add(new Cart
                {
                    UserId = user,
                    ProductId = id,
                    VariantId = variantId,
                    Quantity = quantity
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // =============================
        // REMOVE
        // =============================
        public async Task<IActionResult> Remove(int productId, int? variantId)
        {
            string user = await GetUserId();

            var item = await _context.Carts.FirstOrDefaultAsync(c =>
                c.UserId == user &&
                c.ProductId == productId &&
                c.VariantId == variantId);

            if (item != null)
            {
                _context.Carts.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        // =============================
        // UPDATE VARIANT
        // =============================
        [HttpPost]
        public async Task<IActionResult> UpdateVariant([FromBody] UpdateVariantRequest request)
        {
            string user = await GetUserId();

            var item = await _context.Carts.FirstOrDefaultAsync(c =>
                c.UserId == user &&
                c.ProductId == request.ProductId &&
                c.VariantId == request.OldVariantId);

            if (item == null)
            {
                return Json(new { success = false, message = "Không tìm thấy sản phẩm trong giỏ." });
            }

            var newVariant = await _context.ProductVariants
                .FirstOrDefaultAsync(v => v.VariantId == request.NewVariantId && v.IsActive);

            if (newVariant == null)
            {
                return Json(new { success = false, message = "Biến thể mới không hợp lệ." });
            }

            if (item.Quantity > newVariant.StockQuantity)
            {
                return Json(new { success = false, message = "Số lượng trong giỏ vượt quá tồn kho của biến thể mới." });
            }

            var duplicateItem = await _context.Carts.FirstOrDefaultAsync(c =>
                c.UserId == user &&
                c.ProductId == request.ProductId &&
                c.VariantId == request.NewVariantId);

            if (duplicateItem != null && duplicateItem.CartId != item.CartId)
            {
                if (duplicateItem.Quantity + item.Quantity > newVariant.StockQuantity)
                {
                    return Json(new { success = false, message = "Gộp giỏ sẽ vượt quá tồn kho của biến thể mới." });
                }

                duplicateItem.Quantity += item.Quantity;
                _context.Carts.Remove(item);
            }
            else
            {
                item.VariantId = request.NewVariantId;
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // =============================
        // INCREASE
        // =============================
        public async Task<IActionResult> Increase(int productId, int? variantId)
        {
            string user = await GetUserId();

            var item = await _context.Carts.FirstOrDefaultAsync(c =>
                c.UserId == user &&
                c.ProductId == productId &&
                c.VariantId == variantId);

            if (item == null)
                return RedirectToAction("Index");

            int stock;

            if (variantId.HasValue)
            {
                var variant = await _context.ProductVariants
                    .FirstOrDefaultAsync(v => v.VariantId == variantId.Value && v.IsActive);

                if (variant == null)
                    return RedirectToAction("Index");

                stock = variant.StockQuantity;
            }
            else
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.ProductId == productId);

                if (product == null)
                    return RedirectToAction("Index");

                stock = product.Quantity;
            }

            if (item.Quantity < stock)
            {
                item.Quantity += 1;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        // =============================
        // DECREASE
        // =============================
        public async Task<IActionResult> Decrease(int productId, int? variantId)
        {
            string user = await GetUserId();

            var item = await _context.Carts.FirstOrDefaultAsync(c =>
                c.UserId == user &&
                c.ProductId == productId &&
                c.VariantId == variantId);

            if (item == null)
                return RedirectToAction("Index");

            if (item.Quantity > 1)
            {
                item.Quantity -= 1;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }

    public class UpdateVariantRequest
    {
        public int ProductId { get; set; }
        public int? OldVariantId { get; set; }
        public int NewVariantId { get; set; }
    }
}