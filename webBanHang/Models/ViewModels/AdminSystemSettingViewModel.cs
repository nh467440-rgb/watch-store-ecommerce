using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace webBanHang.Models.ViewModels
{
    public class AdminSystemSettingViewModel
    {
        public int Id { get; set; }

        public string? ShopName { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? SystemEmail { get; set; }

        // KHÔNG bắt buộc nhập lại
        public string? SystemEmailPassword { get; set; }

        public string? PaymentMethod { get; set; }

        public string? BankName { get; set; }

        public string? BankAccount { get; set; }

        // ===== LIÊN HỆ NHANH =====
        public string? FloatingPhone { get; set; }

        public string? FloatingEmail { get; set; }

        public string? FacebookLink { get; set; }

        public string? MessengerLink { get; set; }

        public string? ZaloLink { get; set; }

        public List<string> PaymentMethods { get; set; } = new();

        public List<SelectListItem> Cities { get; set; } = new();
    }
}