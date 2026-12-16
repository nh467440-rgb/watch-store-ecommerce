namespace webBanHang.Models.Entities
{
    public class CouponUsage
    {
        public int Id { get; set; }

        public int CouponId { get; set; }

        public string UserId { get; set; }

        public DateTime UsedDate { get; set; } = DateTime.Now;

        public Coupon Coupon { get; set; }
    }
}
