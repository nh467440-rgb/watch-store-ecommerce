using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using webBanHang.Data;
using webBanHang.Models.Entities;

namespace webBanHang.Controllers
{
    [Authorize(Roles = "Customer")]
    public class FavoriteController : Controller
    {
        private readonly AppDbContext _context;

        public FavoriteController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var favorites = _context.FavoriteProducts
                .Include(x => x.Product)
                    .ThenInclude(p => p.Images)
                .Include(x => x.Product)
                    .ThenInclude(p => p.Discounts)
                .Include(x => x.Product)
                    .ThenInclude(p => p.Category)
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            return View(favorites);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Toggle(int productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var favorite = _context.FavoriteProducts
                .FirstOrDefault(x => x.UserId == userId && x.ProductId == productId);

            if (favorite == null)
            {
                _context.FavoriteProducts.Add(new FavoriteProduct
                {
                    UserId = userId!,
                    ProductId = productId,
                    CreatedAt = DateTime.Now
                });

                TempData["FavoriteSuccess"] = "❤️ Đã thêm vào yêu thích.";
            }
            else
            {
                _context.FavoriteProducts.Remove(favorite);
                TempData["FavoriteSuccess"] = "💔 Đã xóa khỏi yêu thích.";
            }

            _context.SaveChanges();
            return RedirectToAction("Details", "Product", new { id = productId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var favorite = _context.FavoriteProducts
                .FirstOrDefault(x => x.UserId == userId && x.ProductId == productId);

            if (favorite != null)
            {
                _context.FavoriteProducts.Remove(favorite);
                _context.SaveChanges();
            }

            TempData["FavoriteSuccess"] = "💔 Đã xóa khỏi yêu thích.";
            return RedirectToAction(nameof(Index));
        }
    }
}