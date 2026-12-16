using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;
using webBanHang.Models.Entities;

namespace webBanHang.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminShippingController : Controller
    {
        private readonly AppDbContext _context;

        public AdminShippingController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _context.ShippingFees
                .OrderBy(x => x.Region)
                .ThenBy(x => x.City)
                .ToListAsync();

            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ShippingFee model)
        {
            if (!ModelState.IsValid)
            {
                var data = await _context.ShippingFees
                    .OrderBy(x => x.Region)
                    .ThenBy(x => x.City)
                    .ToListAsync();
                return View("Index", data);
            }

            model.City = model.City?.Trim() ?? "";
            model.Region = model.Region?.Trim() ?? "";

            bool exists = await _context.ShippingFees
                .AnyAsync(x => x.City == model.City && x.Region == model.Region);

            if (exists)
            {
                TempData["Error"] = "Tỉnh/thành này đã tồn tại trong vùng đã chọn.";
                return RedirectToAction(nameof(Index));
            }

            _context.ShippingFees.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm phí vận chuyển thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.ShippingFees.FindAsync(id);
            if (item == null) return NotFound();

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ShippingFee model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var item = await _context.ShippingFees.FindAsync(model.Id);
            if (item == null) return NotFound();

            var city = model.City?.Trim() ?? "";
            var region = model.Region?.Trim() ?? "";

            bool exists = await _context.ShippingFees
                .AnyAsync(x => x.Id != model.Id && x.City == city && x.Region == region);

            if (exists)
            {
                ModelState.AddModelError("", "Tỉnh/thành này đã tồn tại trong vùng đã chọn.");
                return View(model);
            }

            item.City = city;
            item.Region = region;
            item.Fee = model.Fee;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật phí vận chuyển thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetCitiesByRegion(string region)
        {
            if (string.IsNullOrWhiteSpace(region))
            {
                return Json(new List<string>());
            }

            var cities = await _context.ShippingFees
                .AsNoTracking()
                .Where(x => x.Region != null && x.Region.Trim() == region.Trim())
                .OrderBy(x => x.City)
                .Select(x => x.City)
                .Distinct()
                .ToListAsync();

            return Json(cities);
        }
    }
}