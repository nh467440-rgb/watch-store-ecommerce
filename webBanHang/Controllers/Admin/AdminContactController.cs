using Microsoft.AspNetCore.Mvc;
using webBanHang.Data;
using webBanHang.Models.Entities;

namespace webBanHang.Controllers.Admin
{
    public class AdminContactController : Controller
    {
        private readonly AppDbContext _context;

        public AdminContactController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var info = _context.ContactInfos.FirstOrDefault();

            if (info == null)
            {
                info = new ContactInfo
                {
                    Email = "",
                    Phone = "",
                    Address = ""
                };

                _context.ContactInfos.Add(info);
                _context.SaveChanges();
            }

            return View(info);
        }

        [HttpPost]
        public IActionResult Update(ContactInfo model)
        {
            if (!ModelState.IsValid)
                return View("Index", model);

            var info = _context.ContactInfos.FirstOrDefault();

            if (info == null)
            {
                _context.ContactInfos.Add(model);
            }
            else
            {
                info.Email = model.Email;
                info.Phone = model.Phone;
                info.Address = model.Address;
            }

            _context.SaveChanges();

            ViewBag.Message = "Cập nhật thành công";

            return View("Index", info ?? model);
        }
    }
}