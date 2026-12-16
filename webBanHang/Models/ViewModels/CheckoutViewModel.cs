using System.ComponentModel.DataAnnotations;
using webBanHang.Models.Entities;

namespace webBanHang.Models.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        public string CustomerName { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        public string Address { get; set; } = null!;

        public string? ShippingCity { get; set; }
        public string? ShippingRegion { get; set; }

        public List<Cart> SelectedCartItems { get; set; } = new();

        public string SelectedItemsString { get; set; } = string.Empty;

        public decimal Subtotal { get; set; }

        public decimal ShippingFee { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal Total => Subtotal + ShippingFee - DiscountAmount;

        public bool IsFromUserAccount { get; set; }

        public string? PaymentMethod { get; set; }

        public List<string> AvailablePaymentMethods { get; set; } = new();

        public string? CouponCode { get; set; }

        public string? AppliedCouponCode { get; set; }

        public string? CouponMessage { get; set; }

        public List<CouponViewModel> CollectedCoupons { get; set; } = new();
    }
}