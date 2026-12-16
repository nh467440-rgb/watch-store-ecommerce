using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;
using webBanHang.Data;
using webBanHang.Models.ViewModels;

namespace webBanHang.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDbContext _context;

        public AdminController(RoleManager<IdentityRole> roleManager, AppDbContext context)
        {
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalCategories = await _context.Categories.CountAsync();
            ViewBag.TotalContacts = await _context.ContactMessages.CountAsync();

            var totalRevenue = await _context
                .Set<RevenueSummary>()
                .FromSqlRaw("SELECT * FROM vw_TongDoanhThu")
                .FirstOrDefaultAsync();

            var todayRevenue = await _context
                .Set<RevenueToday>()
                .FromSqlRaw("SELECT * FROM vw_DoanhThuHomNay")
                .FirstOrDefaultAsync();

            ViewBag.TotalRevenue = totalRevenue?.TongDoanhThu ?? 0;
            ViewBag.TodayRevenue = todayRevenue?.DoanhThuHomNay ?? 0;

            return View();
        }

        public async Task<IActionResult> Revenue(int? month, int? year)
        {
            var query = _context.Orders
                .Where(o => o.Status == "Hoàn thành");

            if (month.HasValue)
            {
                var selectedMonth = month.Value;
                query = query.Where(o => o.OrderDate.Month == selectedMonth);
            }

            if (year.HasValue)
            {
                var selectedYear = year.Value;
                query = query.Where(o => o.OrderDate.Year == selectedYear);
            }

            var data = await query
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new RevenueViewModel
                {
                    Ngay = g.Key,
                    SoDon = g.Count(),
                    DoanhThu = g.Sum(o => o.TotalAmount)
                })
                .OrderBy(x => x.Ngay)
                .ToListAsync();

            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetRevenueDashboard(int? month, int? year)
        {
            var query = _context.Orders
                .Where(o => o.Status == "Hoàn thành");

            if (month.HasValue)
            {
                var selectedMonth = month.Value;
                query = query.Where(o => o.OrderDate.Month == selectedMonth);
            }

            if (year.HasValue)
            {
                var selectedYear = year.Value;
                query = query.Where(o => o.OrderDate.Year == selectedYear);
            }

            var data = await query.ToListAsync();

            var revenueByDay = data
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new
                {
                    ngay = g.Key.ToString("dd/MM"),
                    doanhThu = g.Sum(x => x.TotalAmount)
                })
                .OrderBy(x => x.ngay)
                .ToList();

            var totalRevenue = data.Sum(x => x.TotalAmount);

            var now = DateTime.Now;

            var thisMonth = data
                .Where(o => o.OrderDate.Month == now.Month && o.OrderDate.Year == now.Year)
                .Sum(o => o.TotalAmount);

            var lastMonthDate = now.AddMonths(-1);

            var lastMonth = data
                .Where(o => o.OrderDate.Month == lastMonthDate.Month && o.OrderDate.Year == lastMonthDate.Year)
                .Sum(o => o.TotalAmount);

            return Json(new
            {
                revenueByDay,
                totalRevenue,
                thisMonth,
                lastMonth
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboardPro()
        {
            var now = DateTime.Now;

            var orders = await _context.Orders
                .Where(o => o.Status == "Hoàn thành")
                .ToListAsync();

            var thisMonth = orders
                .Where(o => o.OrderDate.Month == now.Month && o.OrderDate.Year == now.Year)
                .Sum(o => o.TotalAmount);

            var lastMonthDate = now.AddMonths(-1);

            var lastMonth = orders
                .Where(o => o.OrderDate.Month == lastMonthDate.Month && o.OrderDate.Year == lastMonthDate.Year)
                .Sum(o => o.TotalAmount);

            double growth = 0;
            if (lastMonth > 0)
            {
                growth = ((double)(thisMonth - lastMonth) / (double)lastMonth) * 100;
            }

            var newUsers = await _context.Users
                .Where(u => u.CreatedAt.Month == now.Month && u.CreatedAt.Year == now.Year)
                .CountAsync();

            var topProducts = await _context.OrderDetails
                .Include(x => x.Product)
                .Where(x => x.Product != null)
                .GroupBy(x => x.Product.Name)
                .Select(g => new
                {
                    name = g.Key,
                    quantity = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.quantity)
                .Take(5)
                .ToListAsync();

            return Json(new
            {
                thisMonth,
                lastMonth,
                growth,
                newUsers,
                topProducts
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetCategoryPieChart(int? month, int? year)
        {
            var query = _context.OrderDetails
                .Include(od => od.Order)
                .Include(od => od.Product)
                    .ThenInclude(p => p.Category)
                .Where(od =>
                    od.Order != null &&
                    od.Product != null &&
                    od.Product.Category != null &&
                    od.Order.Status == "Hoàn thành");

            if (month.HasValue)
            {
                var selectedMonth = month.Value;
                query = query.Where(od => od.Order.OrderDate.Month == selectedMonth);
            }

            if (year.HasValue)
            {
                var selectedYear = year.Value;
                query = query.Where(od => od.Order.OrderDate.Year == selectedYear);
            }

            var data = await query
                .GroupBy(od => od.Product.Category.CategoryName)
                .Select(g => new
                {
                    categoryName = g.Key,
                    totalRevenue = g.Sum(x => x.Quantity * x.Price)
                })
                .OrderByDescending(x => x.totalRevenue)
                .ToListAsync();

            var grandTotal = data.Sum(x => x.totalRevenue);

            var result = data.Select(x => new
            {
                categoryName = x.categoryName,
                totalRevenue = x.totalRevenue,
                percent = grandTotal > 0
                    ? Math.Round((double)(x.totalRevenue * 100 / grandTotal), 2)
                    : 0
            });

            return Json(result);
        }

        public async Task<IActionResult> ExportPdf(int? month, int? year)
        {
            var query = _context.Orders
                .Where(o => o.Status == "Hoàn thành");

            if (month.HasValue)
            {
                var selectedMonth = month.Value;
                query = query.Where(o => o.OrderDate.Month == selectedMonth);
            }

            if (year.HasValue)
            {
                var selectedYear = year.Value;
                query = query.Where(o => o.OrderDate.Year == selectedYear);
            }

            var data = await query
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new RevenueViewModel
                {
                    Ngay = g.Key,
                    SoDon = g.Count(),
                    DoanhThu = g.Sum(o => o.TotalAmount)
                })
                .OrderBy(x => x.Ngay)
                .ToListAsync();

            ViewBag.Month = month;
            ViewBag.Year = year;

            return new ViewAsPdf("RevenuePdf", data)
            {
                FileName = "BaoCaoDoanhThu.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait
            };
        }

        public IActionResult CreateRole()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole(CreateRoleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var role = new IdentityRole
            {
                Name = model.RoleName
            };

            var result = await _roleManager.CreateAsync(role);

            if (result.Succeeded)
            {
                return RedirectToAction(nameof(ListRoles));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        public IActionResult ListRoles()
        {
            var roles = _roleManager.Roles;
            return View(roles);
        }
    }
}