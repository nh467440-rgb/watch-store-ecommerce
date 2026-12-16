using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;
using webBanHang.Models.Entities;
using webBanHang.Models.ViewModels;

namespace webBanHang.Controllers
{
    public class AdminAboutController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AdminAboutController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var about = _context.AboutPages
                .Include(x => x.Images)
                .OrderByDescending(x => x.AboutPageId)
                .FirstOrDefault();

            if (about == null)
            {
                return View(new AboutPageAdminViewModel());
            }

            var model = new AboutPageAdminViewModel
            {
                AboutPageId = about.AboutPageId,
                MainTitle = about.MainTitle,
                SubTitle = about.SubTitle,
                Content = about.Content,
                IsActive = about.IsActive,
                ExistingImages = about.Images
                    .OrderBy(x => x.DisplayOrder)
                    .ThenBy(x => x.AboutPageImageId)
                    .ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(AboutPageAdminViewModel model)
        {
            if (!ModelState.IsValid)
            {
                if (model.AboutPageId > 0)
                {
                    model.ExistingImages = _context.AboutPageImages
                        .Where(x => x.AboutPageId == model.AboutPageId)
                        .OrderBy(x => x.DisplayOrder)
                        .ThenBy(x => x.AboutPageImageId)
                        .ToList();
                }

                return View("Index", model);
            }

            AboutPage about;

            if (model.AboutPageId > 0)
            {
                about = _context.AboutPages
                    .Include(x => x.Images)
                    .FirstOrDefault(x => x.AboutPageId == model.AboutPageId)!;

                if (about == null)
                {
                    return NotFound();
                }
            }
            else
            {
                about = new AboutPage();
                _context.AboutPages.Add(about);
            }

            about.MainTitle = model.MainTitle;
            about.SubTitle = model.SubTitle;
            about.Content = model.Content;
            about.IsActive = model.IsActive;

            await _context.SaveChangesAsync();

            if (model.ImageFiles != null && model.ImageFiles.Count > 0)
            {
                string uploadFolder = Path.Combine(_environment.WebRootPath, "uploads", "about");

                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                int nextOrder = _context.AboutPageImages
                    .Where(x => x.AboutPageId == about.AboutPageId)
                    .Select(x => (int?)x.DisplayOrder)
                    .Max() ?? 0;

                foreach (var file in model.ImageFiles)
                {
                    if (file != null && file.Length > 0)
                    {
                        string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                        string filePath = Path.Combine(uploadFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        nextOrder++;

                        var image = new AboutPageImage
                        {
                            AboutPageId = about.AboutPageId,
                            ImageUrl = "/uploads/about/" + fileName,
                            DisplayOrder = nextOrder
                        };

                        _context.AboutPageImages.Add(image);
                    }
                }

                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Đã lưu trang giới thiệu thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteImage(int id)
        {
            var image = _context.AboutPageImages.FirstOrDefault(x => x.AboutPageImageId == id);
            if (image == null)
            {
                return NotFound();
            }

            _context.AboutPageImages.Remove(image);
            _context.SaveChanges();

            TempData["Success"] = "Đã xóa ảnh.";
            return RedirectToAction(nameof(Index));
        }
    }
}