using System.ComponentModel.DataAnnotations;

namespace webBanHang.Models.Entities
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public string OrderCode { get; set; } = null!;

        public string UserId { get; set; } = null!;

        public string CustomerName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Address { get; set; } = null!;

        public string? ShippingCity { get; set; }
        public string? ShippingRegion { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal Subtotal { get; set; }
        public decimal ShippingFee { get; set; }

        public decimal DiscountAmount { get; set; }
        public string? CouponCode { get; set; }

        public decimal TotalAmount { get; set; }

        public string? PaymentMethod { get; set; }

        public string Status { get; set; } = "Pending";

        public virtual ApplicationUser? User { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}