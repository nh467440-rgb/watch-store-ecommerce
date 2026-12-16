using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Mail;
using webBanHang.Data;
using webBanHang.Models;
using webBanHang.Models.Entities;

namespace webBanHang.Controllers
{
    public class ContactMessageController : Controller
    {
        private readonly AppDbContext _context;

        public ContactMessageController(AppDbContext context)
        {
            _context = context;
        }

        // Danh sách liên hệ
        public async Task<IActionResult> Index()
        {
            var messages = await _context.ContactMessages
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return View(messages);
        }

        // Xem chi tiết liên hệ
        public async Task<IActionResult> Details(int id)
        {
            var message = await _context.ContactMessages.FirstOrDefaultAsync(x => x.Id == id);
            if (message == null)
            {
                return NotFound();
            }

            message.IsRead = true;
            await _context.SaveChangesAsync();

            return View(message);
        }

        // Form trả lời
        [HttpGet]
        public async Task<IActionResult> Reply(int id)
        {
            var message = await _context.ContactMessages.FirstOrDefaultAsync(x => x.Id == id);
            if (message == null)
            {
                return NotFound();
            }

            message.IsRead = true;
            await _context.SaveChangesAsync();

            var model = new ReplyContactModel
            {
                Id = message.Id,
                CustomerName = message.Name,
                CustomerEmail = message.Email,
                CustomerMessage = message.Message,
                ReplyContent = message.Reply ?? string.Empty
            };

            return View(model);
        }

        // Gửi phản hồi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(ReplyContactModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var message = await _context.ContactMessages.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (message == null)
            {
                return NotFound();
            }

            var setting = await _context.ContactInfos.FirstOrDefaultAsync();
            if (setting == null)
            {
                ModelState.AddModelError("", "Chưa cấu hình email hệ thống.");
                return View(model);
            }

            try
            {
                using var mail = new MailMessage();
                mail.From = new MailAddress(setting.SystemEmail, "TIME STORE");
                mail.To.Add(new MailAddress(message.Email, message.Name));
                mail.Subject = "Phản hồi từ TIME STORE";
                mail.Body = $@"
<h2 style='color:#2c3e50'>Phản hồi từ TIME STORE </h2>
<p>Xin chào <b>{WebUtility.HtmlEncode(message.Name)}</b>,</p>
<p>{WebUtility.HtmlEncode(model.ReplyContent).Replace("\n", "<br/>")}</p>
<hr/>
<p style='color:gray'>
    TIME STORE <br/>
    Cảm ơn bạn đã liên hệ với chúng tôi.
</p>";
                mail.IsBodyHtml = true;

                using var smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(
                    setting.SystemEmail,
                    setting.SystemEmailPassword
                );
                smtp.EnableSsl = true;

                await smtp.SendMailAsync(mail);

                // Lưu lại nội dung đã phản hồi
                message.Reply = model.ReplyContent;
                message.IsReplied = true;
                message.IsRead = true;
                message.RepliedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Đã gửi phản hồi cho khách hàng thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi gửi email: " + ex.Message);
                return View(model);
            }
        }
    }
}