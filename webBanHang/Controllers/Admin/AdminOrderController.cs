using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;
using Rotativa.AspNetCore.Options;
using webBanHang.Data;

namespace webBanHang.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    public class AdminOrderController : Controller
    {
        private readonly AppDbContext _context;

        public AdminOrderController(AppDbContext context)
        {
            _context = context;
        }

        // ================================
        // DANH SÁCH ĐƠN HÀNG
        // ================================
        public IActionResult Index()
        {
            var orders = _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        // ================================
        // CHI TIẾT ĐƠN HÀNG
        // ================================
        public IActionResult Details(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Product)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
                return NotFound();

            return View(order);
        }

        // ================================
        // IN PDF CHI TIẾT ĐƠN HÀNG
        // ================================
        [HttpGet]
        public IActionResult PrintOrderPdf(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Product)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
                return NotFound();

            return new ViewAsPdf("OrderPdf", order)
            {
                FileName = $"don-hang-{order.OrderCode}.pdf",
                PageSize = Size.A4,
                PageOrientation = Orientation.Portrait,
                PageMargins = new Margins(10, 10, 10, 10)
            };
        }

        // ================================
        // CẬP NHẬT TRẠNG THÁI
        // ================================
        public IActionResult UpdateStatus(int id, string status)
        {
            var order = _context.Orders.Find(id);

            if (order == null)
                return NotFound();

            order.Status = status;
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}