using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;
using webBanHang.Models.Entities;
using webBanHang.Models.ViewModels;

namespace webBanHang.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCouponController : Controller
    {
        private readonly AppDbContext _context;

        public AdminCouponController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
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
                    QuantityTotal = x.Quantity,
                    QuantityRemaining = x.Quantity,
                    MinOrderValue = x.MinOrderValue,
                    StartDate = x.StartDate,
                    ExpiryDate = x.ExpiryDate,
                    IsActive = x.IsActive
                })
                .ToListAsync();

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Coupon model)
        {
            if (string.IsNullOrWhiteSpace(model.Code))
            {
                ModelState.AddModelError("Code", "Mã giảm giá không được để trống.");
            }

            if (model.DiscountType == "percent")
            {
                model.DiscountAmount = null;
            }
            else if (model.DiscountType == "amount")
            {
                model.DiscountPercent = null;
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.Coupons.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Tạo mã giảm giá thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var coupon = await _context.Coupons.FindAsync(id);
            if (coupon == null)
            {
                return NotFound();
            }

            return View(coupon);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Coupon model)
        {
            var coupon = await _context.Coupons.FindAsync(model.Id);
            if (coupon == null)
            {
                return NotFound();
            }

            coupon.Code = model.Code;
            coupon.Description = model.Description;
            coupon.DiscountType = model.DiscountType;
            coupon.DiscountPercent = model.DiscountType == "percent" ? model.DiscountPercent : null;
            coupon.DiscountAmount = model.DiscountType == "amount" ? model.DiscountAmount : null;
            coupon.MinOrderValue = model.MinOrderValue;
            coupon.Quantity = model.Quantity;
            coupon.StartDate = model.StartDate;
            coupon.ExpiryDate = model.ExpiryDate;
            coupon.IsActive = model.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật mã giảm giá thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var coupon = await _context.Coupons.FindAsync(id);
            if (coupon == null)
            {
                return NotFound();
            }

            _context.Coupons.Remove(coupon);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xóa mã giảm giá thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Toggle(int id)
        {
            var coupon = await _context.Coupons.FindAsync(id);
            if (coupon == null)
            {
                return NotFound();
            }

            coupon.IsActive = !coupon.IsActive;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã cập nhật trạng thái mã giảm giá.";
            return RedirectToAction(nameof(Index));
        }
    }
}