using Microsoft.AspNetCore.Mvc;
using webBanHang.Models.Entities;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;

namespace webBanHang.Controllers
{
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Category
        public IActionResult Index()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        // POST: Category/Create
        [HttpPost]
        public IActionResult Create(string categoryName)
        {
            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                _context.Categories.Add(new Category
                {
                    CategoryName = categoryName
                });
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // POST: Category/Delete
        [HttpPost]
        public IActionResult Delete(int categoryId)
        {
            var category = _context.Categories
                                   .Include(c => c.Products)
                                   .FirstOrDefault(c => c.CategoryId == categoryId);

            if (category != null)
            {
                // ❗ Nếu có sản phẩm → không cho xóa
                if (category.Products.Any())
                {
                    TempData["Error"] = "Danh mục đang chứa sản phẩm, không thể xóa!";
                }
                else
                {
                    _context.Categories.Remove(category);
                    _context.SaveChanges();
                }
            }

            return RedirectToAction("Index");
        }
    }
}
