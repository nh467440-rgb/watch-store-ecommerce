using webBanHang.Models.Entities;

namespace webBanHang.Helpers
{
    public static class PriceHelper
    {
        public static decimal GetFinalPrice(decimal originalPrice, ProductDiscount? discount)
        {
            if (discount == null || !discount.IsActive)
                return originalPrice;

            var now = DateTime.Now;
            if (discount.StartDate > now || discount.EndDate < now)
                return originalPrice;

            decimal finalPrice = originalPrice;

            if (discount.DiscountType == "Percent")
            {
                finalPrice = originalPrice - (originalPrice * discount.DiscountValue / 100m);
            }
            else if (discount.DiscountType == "FixedPrice")
            {
                finalPrice = discount.DiscountValue;
            }

            return finalPrice < 0 ? 0 : finalPrice;
        }

        public static int GetDiscountPercent(decimal originalPrice, decimal finalPrice)
        {
            if (originalPrice <= 0 || finalPrice >= originalPrice) return 0;
            return (int)Math.Round((originalPrice - finalPrice) / originalPrice * 100m);
        }

        public static decimal GetDiscountAmount(decimal originalPrice, decimal finalPrice)
        {
            return finalPrice < originalPrice ? originalPrice - finalPrice : 0;
        }
    }
}