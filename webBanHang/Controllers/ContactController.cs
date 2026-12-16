using Microsoft.AspNetCore.Mvc;
using webBanHang.Data;
using webBanHang.Models;
using webBanHang.Models.Entities;
using System.Net;
using System.Net.Mail;

namespace webBanHang.Controllers
{
    public class ContactController : Controller
    {
        private readonly AppDbContext _context;

        public ContactController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var info = _context.ContactInfos.FirstOrDefault();
            return View(info);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(ContactModel model)
        {
            var info = _context.ContactInfos.FirstOrDefault();

            if (info == null)
            {
                return Content("Chưa cấu hình thông tin liên hệ hệ thống");
            }

            if (!ModelState.IsValid)
            {
                return View("Index", info);
            }

            try
            {
                var msg = new ContactMessage
                {
                    Name = model.Name,
                    Email = model.Email,
                    Message = model.Message,
                    CreatedAt = DateTime.Now,
                    IsRead = false,
                    IsReplied = false
                };

                _context.ContactMessages.Add(msg);
                await _context.SaveChangesAsync();

                using var mail = new MailMessage();
                mail.From = new MailAddress(info.SystemEmail, "TIME STORE ");
                mail.To.Add(info.SystemEmail);
                mail.ReplyToList.Add(new MailAddress(model.Email, model.Name));
                mail.Subject = "Liên hệ mới từ TIME STORE ";
                mail.Body =
$@"Tên: {model.Name}
Email: {model.Email}

Nội dung:
{model.Message}";
                mail.IsBodyHtml = false;

                using var smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(
                    info.SystemEmail,
                    info.SystemEmailPassword
                );
                smtp.EnableSsl = true;

                await smtp.SendMailAsync(mail);

                return RedirectToAction("Success");
            }
            catch (Exception ex)
            {
                return Content("Lỗi gửi email: " + ex.Message);
            }
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}