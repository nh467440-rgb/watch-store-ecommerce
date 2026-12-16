using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;
using webBanHang.Models.Entities;
using System.Linq;

namespace webBanHang.Controllers.Admin
{
    public class ProductAttributeController : Controller
    {
        private readonly AppDbContext _context;

        public ProductAttributeController(AppDbContext context)
        {
            _context = context;
        }

        // ==============================
        // DANH SÁCH THUỘC TÍNH
        // ==============================
        public IActionResult Index()
        {
            var data = _context.ProductAttributes
                .Include(x => x.Values)
                .OrderBy(x => x.AttributeName)
                .ToList();

            // Thống kê (optional - giữ lại để hiển thị trong view nếu cần)
            var stats = data.Select(a => new
            {
                Name = a.AttributeName,
                Count = a.Values?.Count ?? 0
            }).ToList();

            ViewBag.AttributeStats = stats;
            return View(data);
        }

        // ==============================
        // THÊM THUỘC TÍNH (POST)
        // ==============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateAttribute(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Tên thuộc tính không được để trống.";
                return RedirectToAction("Index");
            }

            name = name.Trim();

            // Kiểm tra trùng tên
            if (_context.ProductAttributes.Any(a => a.AttributeName == name))
            {
                TempData["Error"] = "Thuộc tính này đã tồn tại.";
                return RedirectToAction("Index");
            }

            var attr = new ProductAttribute { AttributeName = name };
            _context.ProductAttributes.Add(attr);
            _context.SaveChanges();

            TempData["Success"] = "Thêm thuộc tính thành công!";
            return RedirectToAction("Index");
        }

        // ==============================
        // SỬA THUỘC TÍNH - GET
        // ==============================
        public IActionResult EditAttribute(int id)
        {
            var attr = _context.ProductAttributes.Find(id);
            if (attr == null)
            {
                TempData["Error"] = "Không tìm thấy thuộc tính.";
                return RedirectToAction("Index");
            }
            return View(attr);
        }

        // ==============================
        // SỬA THUỘC TÍNH - POST
        // ==============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditAttribute(ProductAttribute model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var attr = _context.ProductAttributes.Find(model.AttributeId);
            if (attr == null)
            {
                TempData["Error"] = "Không tìm thấy thuộc tính.";
                return RedirectToAction("Index");
            }

            // Kiểm tra trùng tên (trừ chính nó)
            if (_context.ProductAttributes.Any(a => a.AttributeName == model.AttributeName && a.AttributeId != model.AttributeId))
            {
                ModelState.AddModelError("AttributeName", "Tên thuộc tính đã tồn tại.");
                return View(model);
            }

            attr.AttributeName = model.AttributeName;
            _context.SaveChanges();

            TempData["Success"] = "Cập nhật thuộc tính thành công!";
            return RedirectToAction("Index");
        }

        // ==============================
        // XÓA THUỘC TÍNH (POST)
        // ==============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAttribute(int id)
        {
            var attr = _context.ProductAttributes
                .Include(x => x.Values)
                .FirstOrDefault(x => x.AttributeId == id);

            if (attr == null)
            {
                TempData["Error"] = "Không tìm thấy thuộc tính.";
                return RedirectToAction("Index");
            }

            _context.ProductAttributeValues.RemoveRange(attr.Values ?? new List<ProductAttributeValue>());
            _context.ProductAttributes.Remove(attr);
            _context.SaveChanges();

            TempData["Success"] = "Xóa thuộc tính thành công!";
            return RedirectToAction("Index");
        }

        // ==============================
        // THÊM GIÁ TRỊ (VALUE) - POST
        // ==============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateValue(int attributeId, string valueName, decimal defaultPrice)
        {
            if (string.IsNullOrWhiteSpace(valueName))
            {
                TempData["Error"] = "Tên giá trị không được để trống.";
                return RedirectToAction("Index");
            }

            var attrExists = _context.ProductAttributes.Any(a => a.AttributeId == attributeId);
            if (!attrExists)
            {
                TempData["Error"] = "Thuộc tính không tồn tại.";
                return RedirectToAction("Index");
            }

            var value = new ProductAttributeValue
            {
                AttributeId = attributeId,
                ValueName = valueName.Trim(),
                DefaultPrice = defaultPrice
            };

            _context.ProductAttributeValues.Add(value);
            _context.SaveChanges();

            TempData["Success"] = "Thêm giá trị thành công!";
            return RedirectToAction("Index");
        }

        // ==============================
        // SỬA GIÁ TRỊ - GET
        // ==============================
        public IActionResult EditValue(int id)
        {
            var value = _context.ProductAttributeValues.Find(id);
            if (value == null)
            {
                TempData["Error"] = "Không tìm thấy giá trị.";
                return RedirectToAction("Index");
            }
            return View(value);
        }

        // ==============================
        // SỬA GIÁ TRỊ - POST
        // ==============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditValue(ProductAttributeValue model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var value = _context.ProductAttributeValues.Find(model.ValueId);
            if (value == null)
            {
                TempData["Error"] = "Không tìm thấy giá trị.";
                return RedirectToAction("Index");
            }

            value.ValueName = model.ValueName.Trim();
            value.DefaultPrice = model.DefaultPrice;
            _context.SaveChanges();

            TempData["Success"] = "Cập nhật giá trị thành công!";
            return RedirectToAction("Index");
        }

        // ==============================
        // XÓA GIÁ TRỊ - POST
        // ==============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteValue(int id)
        {
            var value = _context.ProductAttributeValues.Find(id);
            if (value == null)
            {
                TempData["Error"] = "Không tìm thấy giá trị.";
                return RedirectToAction("Index");
            }

            _context.ProductAttributeValues.Remove(value);
            _context.SaveChanges();

            TempData["Success"] = "Xóa giá trị thành công!";
            return RedirectToAction("Index");
        }
    }
}