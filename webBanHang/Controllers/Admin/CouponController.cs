using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;
using webBanHang.Models.Entities;
using webBanHang.Models.ViewModels;

namespace webBanHang.Controllers
{
    public class CouponController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CouponController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var model = await _context.Coupons
                .OrderByDescending(x => x.Id)
                .Select(x => new CouponViewModel
                {
                    Id = x.Id,
                    Code = x.Code,
                    Description = x.Description,
                    DiscountType = x.DiscountType,
                    DiscountAmount = x.DiscountAmount,
                    DiscountPercent = x.DiscountPercent,
                    MinOrderValue = x.MinOrderValue,
                    IsActive = x.IsActive,
                    ExpiryDate = x.ExpiryDate
                })
                .ToListAsync();

            if (user != null)
            {
                var collectedStatus = await _context.UserCoupons
                    .Where(x => x.UserId == user.Id)
                    .ToDictionaryAsync(x => x.CouponId, x => x);

                foreach (var item in model)
                {
                    if (collectedStatus.TryGetValue(item.Id, out var userCoupon))
                    {
                        item.IsCollected = true;
                        item.IsUsed = userCoupon.IsUsed;
                    }
                }
            }

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Collect(int couponId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new
                {
                    returnUrl = Url.Action("Index", "Coupon")
                });
            }

            var coupon = await _context.Coupons
                .FirstOrDefaultAsync(x => x.Id == couponId && x.IsActive);

            if (coupon == null)
            {
                TempData["Error"] = "Mã giảm giá không tồn tại hoặc đã ngừng hoạt động.";
                return RedirectToAction(nameof(Index));
            }

            if (coupon.ExpiryDate.HasValue && coupon.ExpiryDate.Value.Date < DateTime.Now.Date)
            {
                TempData["Error"] = "Mã giảm giá đã hết hạn.";
                return RedirectToAction(nameof(Index));
            }

            var existed = await _context.UserCoupons
                .AnyAsync(x => x.UserId == user.Id && x.CouponId == couponId);

            if (existed)
            {
                TempData["Info"] = "Bạn đã sưu tầm mã này rồi.";
                return RedirectToAction(nameof(Index));
            }

            var userCoupon = new UserCoupon
            {
                UserId = user.Id,
                CouponId = coupon.Id,
                CollectedAt = DateTime.Now,
                IsUsed = false
            };

            _context.UserCoupons.Add(userCoupon);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Sưu tầm mã thành công.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UseNow(int couponId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new
                {
                    returnUrl = Url.Action("Index", "Coupon")
                });
            }

            var userCoupon = await _context.UserCoupons
                .Include(x => x.Coupon)
                .FirstOrDefaultAsync(x => x.UserId == user.Id && x.CouponId == couponId);

            if (userCoupon == null)
            {
                TempData["Error"] = "Bạn chưa sưu tầm mã này.";
                return RedirectToAction(nameof(Index));
            }

            if (userCoupon.IsUsed)
            {
                TempData["Info"] = "Mã này đã được sử dụng.";
                return RedirectToAction(nameof(Index));
            }

            if (userCoupon.Coupon == null || !userCoupon.Coupon.IsActive)
            {
                TempData["Error"] = "Mã giảm giá hiện không còn khả dụng.";
                return RedirectToAction(nameof(Index));
            }

            if (userCoupon.Coupon.ExpiryDate.HasValue && userCoupon.Coupon.ExpiryDate.Value.Date < DateTime.Now.Date)
            {
                TempData["Error"] = "Mã giảm giá đã hết hạn.";
                return RedirectToAction(nameof(Index));
            }

            HttpContext.Session.SetString("SelectedCouponCode", userCoupon.Coupon.Code);
            TempData["Success"] = $"Đã chọn mã {userCoupon.Coupon.Code}. Bạn có thể dùng khi thanh toán.";

            return RedirectToAction("Index", "Checkout");
        }
    }
}