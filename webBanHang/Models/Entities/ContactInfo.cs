using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webBanHang.Models.Entities
{
    public class ContactInfo
    {
        public int Id { get; set; }

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        // email gửi mail
        public string? SystemEmail { get; set; }

        // app password gmail
        public string? SystemEmailPassword { get; set; }

        public string? City { get; set; }

        public string? PaymentMethod { get; set; } // COD hoặc QR

        public string? BankName { get; set; }

        public string? BankAccount { get; set; }

        public string? ShopName { get; set; }

        public string? AdminEmail { get; set; }
        public string? FloatingPhone { get; set; }
        public string? FloatingEmail { get; set; }
        public string? FacebookLink { get; set; }
        public string? MessengerLink { get; set; }
        public string? ZaloLink { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public string? CreatedByUserId { get; set; }
        public string? UpdatedByUserId { get; set; }

        [ForeignKey(nameof(CreatedByUserId))]
        public virtual ApplicationUser? CreatedByUser { get; set; }

        [ForeignKey(nameof(UpdatedByUserId))]
        public virtual ApplicationUser? UpdatedByUser { get; set; }
    }
}