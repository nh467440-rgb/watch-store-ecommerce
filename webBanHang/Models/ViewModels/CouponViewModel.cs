using System;

namespace webBanHang.Models.ViewModels
{
    public class CouponViewModel
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string DiscountType { get; set; } = string.Empty;

        public decimal? DiscountAmount { get; set; }

        public int? DiscountPercent { get; set; }

        public int QuantityTotal { get; set; }

        public int QuantityRemaining { get; set; }

        public decimal MinOrderValue { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public bool IsActive { get; set; }

        public bool IsCollected { get; set; }

        public bool IsUsed { get; set; }

        public int RemainingDays
        {
            get
            {
                if (!ExpiryDate.HasValue) return -1;
                return (ExpiryDate.Value.Date - DateTime.Now.Date).Days;
            }
        }
    }
}