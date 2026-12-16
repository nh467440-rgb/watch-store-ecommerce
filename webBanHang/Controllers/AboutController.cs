using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;

namespace webBanHang.Controllers
{
    public class AboutController : Controller
    {
        private readonly AppDbContext _context;

        public AboutController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var aboutPage = _context.AboutPages
                .Include(x => x.Images)
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.AboutPageId)
                .FirstOrDefault();

            return View(aboutPage);
        }
    }
}