using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;
using webBanHang.Models.Entities;

namespace webBanHang.Controllers
{
    public class AdminNewsTagsController : Controller
    {
        private readonly AppDbContext _context;

        public AdminNewsTagsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var tags = await _context.NewsTags
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return View(tags);
        }

        public IActionResult Create(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new NewsTag());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NewsTag model, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.NewsTags.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm thẻ thành công.";

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id, string? returnUrl = null)
        {
            var tag = await _context.NewsTags.FindAsync(id);
            if (tag == null)
            {
                return NotFound();
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(tag);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NewsTag model, string? returnUrl = null)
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

            var tag = await _context.NewsTags.FindAsync(id);
            if (tag == null)
            {
                return NotFound();
            }

            tag.Name = model.Name;
            tag.Slug = model.Slug;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật thẻ thành công.";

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
            var tag = await _context.NewsTags
                .Include(x => x.NewsPostTags)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (tag == null)
            {
                return NotFound();
            }

            if (tag.NewsPostTags.Any())
            {
                TempData["Error"] = "Không thể xóa thẻ này vì đang có bài viết sử dụng.";
                return RedirectToAction(nameof(Index));
            }

            _context.NewsTags.Remove(tag);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã xóa thẻ thành công.";
            return RedirectToAction(nameof(Index));
        }
    }
}