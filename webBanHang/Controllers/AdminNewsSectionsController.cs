using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;
using webBanHang.Models.Entities;

namespace webBanHang.Controllers
{
    public class AdminNewsSectionsController : Controller
    {
        private readonly AppDbContext _context;

        public AdminNewsSectionsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var sections = await _context.NewsSections
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return View(sections);
        }

        public IActionResult Create(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new NewsSection());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NewsSection model, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.NewsSections.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm chuyên mục thành công.";

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id, string? returnUrl = null)
        {
            var section = await _context.NewsSections.FindAsync(id);
            if (section == null)
            {
                return NotFound();
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(section);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NewsSection model, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var section = await _context.NewsSections.FindAsync(id);
            if (section == null)
            {
                return NotFound();
            }

            section.Name = model.Name;
            section.Slug = model.Slug;
            section.Description = model.Description;
            section.IsActive = model.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật chuyên mục thành công.";

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var section = await _context.NewsSections
                .Include(x => x.NewsPosts)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (section == null)
            {
                return NotFound();
            }

            if (section.NewsPosts.Any())
            {
                TempData["Error"] = "Không thể xóa chuyên mục này vì đang có bài viết sử dụng.";
                return RedirectToAction(nameof(Index));
            }

            _context.NewsSections.Remove(section);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã xóa chuyên mục thành công.";
            return RedirectToAction(nameof(Index));
        }
    }
}