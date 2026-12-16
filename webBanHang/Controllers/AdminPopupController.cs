using Microsoft.AspNetCore.Mvc;
using webBanHang.Data;
using webBanHang.Models.Entities;
using webBanHang.Models.ViewModels;

namespace webBanHang.Controllers
{
    public class AdminPopupController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AdminPopupController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var popup = _context.PopupSettings
                .OrderByDescending(x => x.PopupSettingId)
                .FirstOrDefault();

            if (popup == null)
            {
                return View(new PopupSettingViewModel
                {
                    ButtonText = "Liên hệ ngay",
                    ButtonLink = "/Contact",
                    IsActive = true
                });
            }

            var model = new PopupSettingViewModel
            {
                PopupSettingId = popup.PopupSettingId,
                Title = popup.Title,
                Description = popup.Description,
                ButtonText = popup.ButtonText,
                ButtonLink = popup.ButtonLink,
                ExistingImageUrl = popup.ImageUrl,
                IsActive = popup.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(PopupSettingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            PopupSetting popup;

            if (model.PopupSettingId > 0)
            {
                popup = _context.PopupSettings.FirstOrDefault(x => x.PopupSettingId == model.PopupSettingId);

                if (popup == null)
                {
                    return NotFound();
                }
            }
            else
            {
                popup = new PopupSetting();
                _context.PopupSettings.Add(popup);
            }

            popup.Title = model.Title;
            popup.Description = model.Description;
            popup.ButtonText = string.IsNullOrWhiteSpace(model.ButtonText) ? "Liên hệ ngay" : model.ButtonText;
            popup.ButtonLink = string.IsNullOrWhiteSpace(model.ButtonLink) ? "/Contact" : model.ButtonLink;
            popup.IsActive = model.IsActive;

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                string uploadFolder = Path.Combine(_environment.WebRootPath, "uploads", "popup");

                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ImageFile.FileName);
                string filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                popup.ImageUrl = "/uploads/popup/" + fileName;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã lưu cài đặt popup thành công.";
            return RedirectToAction(nameof(Index));
        }
    }
}
