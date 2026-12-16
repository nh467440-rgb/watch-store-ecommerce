namespace webBanHang.Models.Entities
{
    public class Coupon
    {
        public int Id { get; set; }
        public string Code { get; set; }

        public string? Description { get; set; }   // ⭐ THÊM

        public string DiscountType { get; set; }

        public int? DiscountPercent { get; set; }
        public decimal? DiscountAmount { get; set; }

        public int Quantity { get; set; }

        public decimal MinOrderValue { get; set; }

        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime? ExpiryDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}