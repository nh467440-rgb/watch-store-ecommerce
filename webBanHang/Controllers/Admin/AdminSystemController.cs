using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using webBanHang.Data;
using webBanHang.Models.Entities;
using webBanHang.Models.ViewModels;

namespace webBanHang.Controllers.Admin
{
    public class AdminSystemController : Controller
    {
        private readonly AppDbContext _context;

        public AdminSystemController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var setting = _context.ContactInfos.FirstOrDefault();

            if (setting == null)
            {
                setting = new ContactInfo();
            }

            var cityList = _context.ShippingFees
                .Where(x => !string.IsNullOrEmpty(x.City))
                .Select(x => x.City!)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            var model = new AdminSystemSettingViewModel
            {
                Id = setting.Id,
                ShopName = setting.ShopName,
                Email = setting.Email,
                Phone = setting.Phone,
                Address = setting.Address,
                City = setting.City,
                SystemEmail = setting.SystemEmail,

                // Không đổ password cũ ra màn hình
                SystemEmailPassword = string.Empty,

                PaymentMethod = setting.PaymentMethod,
                BankName = setting.BankName,
                BankAccount = setting.BankAccount,

                FloatingPhone = setting.FloatingPhone,
                FloatingEmail = setting.FloatingEmail,
                FacebookLink = setting.FacebookLink,
                MessengerLink = setting.MessengerLink,
                ZaloLink = setting.ZaloLink,

                PaymentMethods = string.IsNullOrWhiteSpace(setting.PaymentMethod)
                    ? new List<string>()
                    : setting.PaymentMethod.Split(',').Select(x => x.Trim()).ToList(),

                Cities = cityList.Select(city => new SelectListItem
                {
                    Value = city,
                    Text = city,
                    Selected = city == setting.City
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(AdminSystemSettingViewModel model)
        {
            try
            {
                var setting = _context.ContactInfos.FirstOrDefault();

                if (setting == null)
                {
                    setting = new ContactInfo();
                    _context.ContactInfos.Add(setting);
                }

                // ===== SHOP INFO =====
                setting.ShopName = model.ShopName?.Trim();
                setting.Email = model.Email?.Trim();
                setting.Phone = model.Phone?.Trim();
                setting.Address = model.Address?.Trim();
                setting.City = model.City?.Trim();

                // ===== EMAIL SYSTEM =====
                setting.SystemEmail = model.SystemEmail?.Trim();

                // Chỉ cập nhật password nếu admin có nhập mới
                if (!string.IsNullOrWhiteSpace(model.SystemEmailPassword))
                {
                    setting.SystemEmailPassword = model.SystemEmailPassword.Trim();
                }

                // ===== PAYMENT METHOD =====
                if (model.PaymentMethods != null && model.PaymentMethods.Any())
                {
                    setting.PaymentMethod = string.Join(",", model.PaymentMethods);
                }
                else
                {
                    setting.PaymentMethod = string.Empty;
                }

                // ===== BANK =====
                if (model.PaymentMethods != null && model.PaymentMethods.Contains("QR"))
                {
                    setting.BankName = model.BankName?.Trim();
                    setting.BankAccount = model.BankAccount?.Trim();
                }
                else
                {
                    setting.BankName = null;
                    setting.BankAccount = null;
                }

                // ===== LIÊN HỆ NHANH =====
                setting.FloatingPhone = model.FloatingPhone?.Trim();
                setting.FloatingEmail = model.FloatingEmail?.Trim();
                setting.FacebookLink = model.FacebookLink?.Trim();
                setting.MessengerLink = model.MessengerLink?.Trim();
                setting.ZaloLink = model.ZaloLink?.Trim();

                _context.SaveChanges();

                TempData["Message"] = "Lưu cài đặt thành công";
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception ex)
            {
                return Content("Lỗi: " + ex.Message);
            }
        }
    }
}