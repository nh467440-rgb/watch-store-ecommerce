using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using webBanHang.Data;
using webBanHang.Models.Entities;

namespace webBanHang.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BannerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public BannerController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            var banners = _context.Banners
                .OrderBy(x => x.DisplayOrder)
                .ThenByDescending(x => x.BannerId)
                .ToList();

            return View(banners);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Banner banner, IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                ModelState.AddModelError("ImageUrl", "Vui lòng chọn ảnh banner.");
            }

            if (!ModelState.IsValid)
            {
                return View(banner);
            }

            string folder = Path.Combine(_env.WebRootPath, "HinhAnh", "banner");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            string filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                imageFile.CopyTo(stream);
            }

            banner.ImageUrl = "/HinhAnh/banner/" + fileName;

            _context.Banners.Add(banner);
            _context.SaveChanges();

            TempData["Success"] = "✅ Thêm banner thành công.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var banner = _context.Banners.FirstOrDefault(x => x.BannerId == id);
            if (banner == null)
            {
                return NotFound();
            }

            return View(banner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Banner banner, IFormFile? imageFile)
        {
            var existingBanner = _context.Banners.FirstOrDefault(x => x.BannerId == banner.BannerId);
            if (existingBanner == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                banner.ImageUrl = existingBanner.ImageUrl;
                return View(banner);
            }

            existingBanner.Title = banner.Title;
            existingBanner.Subtitle = banner.Subtitle;
            existingBanner.Description = banner.Description;
            existingBanner.ButtonText = banner.ButtonText;
            existingBanner.LinkUrl = banner.LinkUrl;
            existingBanner.DisplayOrder = banner.DisplayOrder;
            existingBanner.IsActive = banner.IsActive;

            if (imageFile != null && imageFile.Length > 0)
            {
                string folder = Path.Combine(_env.WebRootPath, "HinhAnh", "banner");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                if (!string.IsNullOrWhiteSpace(existingBanner.ImageUrl))
                {
                    string oldFilePath = Path.Combine(
                        _env.WebRootPath,
                        existingBanner.ImageUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString())
                    );

                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                existingBanner.ImageUrl = "/HinhAnh/banner/" + fileName;
            }

            _context.SaveChanges();

            TempData["Success"] = "✅ Cập nhật banner thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var banner = _context.Banners.FirstOrDefault(x => x.BannerId == id);
            if (banner == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(banner.ImageUrl))
            {
                string filePath = Path.Combine(
                    _env.WebRootPath,
                    banner.ImageUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString())
                );

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _context.Banners.Remove(banner);
            _context.SaveChanges();

            TempData["Success"] = "✅ Xóa banner thành công.";
            return RedirectToAction(nameof(Index));
        }
    }
}