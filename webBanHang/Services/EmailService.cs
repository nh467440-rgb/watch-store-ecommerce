using System.Net;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;

public class EmailService
{
    private readonly AppDbContext _context;

    public EmailService(AppDbContext context)
    {
        _context = context;
    }

    public async Task SendEmail(string to, string subject, string body)
    {
        var config = await _context.ContactInfos.FirstOrDefaultAsync();

        if (config == null)
            throw new Exception("Chưa cấu hình ContactInfos.");

        if (string.IsNullOrWhiteSpace(config.SystemEmail) ||
            string.IsNullOrWhiteSpace(config.SystemEmailPassword))
            throw new Exception("Thiếu cấu hình email hệ thống.");

        if (string.IsNullOrWhiteSpace(to))
            throw new Exception("Email người nhận không hợp lệ.");

        using var smtp = new SmtpClient("smtp.gmail.com", 587)
        {
            Credentials = new NetworkCredential(
                config.SystemEmail,
                config.SystemEmailPassword
            ),
            EnableSsl = true
        };

        using var message = new MailMessage
        {
            From = new MailAddress(config.SystemEmail, "TIME STORE "),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        message.To.Add(to);

        await smtp.SendMailAsync(message);
    }

    public async Task SendAdminEmail(string subject, string body)
    {
        var config = await _context.ContactInfos.FirstOrDefaultAsync();

        if (config == null)
            throw new Exception("Chưa cấu hình ContactInfos.");

        if (string.IsNullOrWhiteSpace(config.SystemEmail) ||
            string.IsNullOrWhiteSpace(config.SystemEmailPassword))
            throw new Exception("Thiếu cấu hình email hệ thống.");

        // Ưu tiên email admin riêng, nếu chưa có thì dùng SystemEmail
        var adminEmail = !string.IsNullOrWhiteSpace(config.AdminEmail)
            ? config.AdminEmail
            : config.SystemEmail;

        using var smtp = new SmtpClient("smtp.gmail.com", 587)
        {
            Credentials = new NetworkCredential(
                config.SystemEmail,
                config.SystemEmailPassword
            ),
            EnableSsl = true
        };

        using var message = new MailMessage
        {
            From = new MailAddress(config.SystemEmail, "TIME STORE"),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        message.To.Add(adminEmail);

        await smtp.SendMailAsync(message);
    }
}