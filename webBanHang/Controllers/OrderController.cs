using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;
using webBanHang.Helpers;
using webBanHang.Models.Entities;
using webBanHang.Models.ViewModels;

namespace webBanHang.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly EmailService _emailService;
        private readonly ViewRenderService _viewRender;

        public OrderController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager,
            EmailService emailService,
            ViewRenderService viewRender)
        {
            _context = context;
            _userManager = userManager;
            _emailService = emailService;
            _viewRender = viewRender;
        }

        // ===================== CHECKOUT SELECTED =====================
        [HttpGet]
        public async Task<IActionResult> CheckoutSelected(string items)
        {
            if (string.IsNullOrWhiteSpace(items))
                return RedirectToAction("Index", "Cart");

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var selectedIds = items.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToHashSet();

            var cartItems = await _context.Carts
                .Include(c => c.Product)
                    .ThenInclude(p => p.Images)
                .Include(c => c.Product)
                    .ThenInclude(p => p.Discounts)
                .Include(c => c.Variant)
                    .ThenInclude(v => v!.VariantValues)
                        .ThenInclude(vv => vv.Value)
                .Where(c => c.UserId == user.Id)
                .ToListAsync();

            var selectedCartItems = cartItems
                .Where(c => selectedIds.Contains($"{c.ProductId}-{c.VariantId ?? 0}"))
                .ToList();

            if (!selectedCartItems.Any())
            {
                TempData["Error"] = "Không có sản phẩm.";
                return RedirectToAction("Index", "Cart");
            }

            decimal subtotal = selectedCartItems.Sum(c => GetCartItemFinalUnitPrice(c) * c.Quantity);

            var collectedCoupons = await GetCollectedCouponsAsync(user.Id);

            var model = new CheckoutViewModel
            {
                CustomerName = user.FullName ?? "",
                Email = user.Email ?? "",
                Phone = user.PhoneNumber ?? "",
                Address = user.Address ?? "",
                ShippingCity = user.ShippingCity,
                ShippingRegion = user.ShippingRegion,
                SelectedCartItems = selectedCartItems,
                Subtotal = subtotal,
                ShippingFee = 0,
                DiscountAmount = 0,
                CouponCode = "",
                AppliedCouponCode = "",
                CouponMessage = "",
                SelectedItemsString = items,
                CollectedCoupons = collectedCoupons
            };

            await LoadContactInfoToViewModel(model);

            return View("Checkout", model);
        }

        // ===================== POST CHECKOUT =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            await LoadContactInfoToViewModel(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            model.CollectedCoupons = await GetCollectedCouponsAsync(user.Id);

            if (string.IsNullOrWhiteSpace(model.SelectedItemsString))
            {
                TempData["Error"] = "Không tìm thấy sản phẩm cần thanh toán.";
                return RedirectToAction("Index", "Cart");
            }

            var selectedIds = model.SelectedItemsString.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToHashSet();

            var cartItems = await _context.Carts
                .Include(c => c.Product)
                    .ThenInclude(p => p.Images)
                .Include(c => c.Product)
                    .ThenInclude(p => p.Discounts)
                .Include(c => c.Variant)
                    .ThenInclude(v => v!.VariantValues)
                        .ThenInclude(vv => vv.Value)
                .Where(c => c.UserId == user.Id)
                .ToListAsync();

            var selectedCartItems = cartItems
                .Where(c => selectedIds.Contains($"{c.ProductId}-{c.VariantId ?? 0}"))
                .ToList();

            if (!selectedCartItems.Any())
            {
                TempData["Error"] = "Không có sản phẩm để đặt hàng.";
                return RedirectToAction("Index", "Cart");
            }

            decimal subtotal = selectedCartItems.Sum(c => GetCartItemFinalUnitPrice(c) * c.Quantity);

            var shipping = await _context.ShippingFees
                .FirstOrDefaultAsync(x => x.City == model.ShippingCity);

            decimal shippingFee = shipping?.Fee ?? 0;
            decimal discountAmount = 0;

            model.SelectedCartItems = selectedCartItems;
            model.Subtotal = subtotal;
            model.ShippingFee = shippingFee;
            model.DiscountAmount = 0;

            if (!ModelState.IsValid)
                return View("Checkout", model);

            UserCoupon? appliedUserCoupon = null;
            Coupon? appliedCoupon = null;

            var enteredCouponCode = (model.CouponCode ?? "").Trim().ToUpper();

            if (!string.IsNullOrWhiteSpace(enteredCouponCode))
            {
                appliedUserCoupon = await _context.UserCoupons
                    .Include(x => x.Coupon)
                    .FirstOrDefaultAsync(x =>
                        x.UserId == user.Id &&
                        !x.IsUsed &&
                        x.Coupon != null &&
                        x.Coupon.Code.ToUpper() == enteredCouponCode);

                if (appliedUserCoupon == null || appliedUserCoupon.Coupon == null)
                {
                    ModelState.AddModelError("CouponCode", "Mã giảm giá không tồn tại trong danh sách mã bạn đã sưu tầm.");
                    return View("Checkout", model);
                }

                appliedCoupon = appliedUserCoupon.Coupon;

                if (!appliedCoupon.IsActive)
                {
                    ModelState.AddModelError("CouponCode", "Mã giảm giá hiện không còn khả dụng.");
                    return View("Checkout", model);
                }

                if (appliedCoupon.ExpiryDate.HasValue && appliedCoupon.ExpiryDate.Value.Date < DateTime.Now.Date)
                {
                    ModelState.AddModelError("CouponCode", "Mã giảm giá đã hết hạn.");
                    return View("Checkout", model);
                }

                if (appliedCoupon.Quantity <= 0)
                {
                    ModelState.AddModelError("CouponCode", "Mã giảm giá đã hết lượt sử dụng.");
                    return View("Checkout", model);
                }

                var orderAmountForCoupon = subtotal + shippingFee;

                if (orderAmountForCoupon < appliedCoupon.MinOrderValue)
                {
                    var needMore = appliedCoupon.MinOrderValue - orderAmountForCoupon;
                    ModelState.AddModelError("CouponCode", $"Đơn hàng chưa đạt giá trị tối thiểu. Bạn cần mua thêm {needMore:N0} đ để áp mã.");
                    return View("Checkout", model);
                }

                if (appliedCoupon.DiscountType == "percent" && appliedCoupon.DiscountPercent.HasValue)
                {
                    discountAmount = orderAmountForCoupon * appliedCoupon.DiscountPercent.Value / 100m;
                }
                else if (appliedCoupon.DiscountType == "amount" && appliedCoupon.DiscountAmount.HasValue)
                {
                    discountAmount = appliedCoupon.DiscountAmount.Value;
                }

                if (discountAmount > orderAmountForCoupon)
                {
                    discountAmount = orderAmountForCoupon;
                }

                model.DiscountAmount = discountAmount;
                model.AppliedCouponCode = appliedCoupon.Code;
            }

            user.FullName = model.CustomerName;
            user.PhoneNumber = model.Phone;
            user.Address = model.Address;
            user.ShippingCity = model.ShippingCity ?? "";
            user.ShippingRegion = model.ShippingRegion ?? "";

            var updateUserResult = await _userManager.UpdateAsync(user);
            if (!updateUserResult.Succeeded)
            {
                foreach (var error in updateUserResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View("Checkout", model);
            }

            var finalTotal = subtotal + shippingFee - discountAmount;
            if (finalTotal < 0)
            {
                finalTotal = 0;
            }

            var order = new Order
            {
                UserId = user.Id,
                OrderCode = "ORD" + DateTime.Now.Ticks.ToString().Substring(10),

                CustomerName = model.CustomerName,
                Email = model.Email,
                Phone = model.Phone,
                Address = model.Address,

                ShippingCity = model.ShippingCity,
                ShippingRegion = model.ShippingRegion,

                Subtotal = subtotal,
                ShippingFee = shippingFee,
                DiscountAmount = discountAmount,
                CouponCode = appliedCoupon?.Code,
                TotalAmount = finalTotal,

                PaymentMethod = model.PaymentMethod,
                Status = "Chờ xử lý",
                OrderDate = DateTime.Now,
                OrderDetails = new List<OrderDetail>()
            };

            foreach (var item in selectedCartItems)
            {
                var unitPrice = GetCartItemFinalUnitPrice(item);

                order.OrderDetails.Add(new OrderDetail
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = unitPrice
                });
            }

            _context.Orders.Add(order);

            if (appliedUserCoupon != null && appliedCoupon != null)
            {
                appliedUserCoupon.IsUsed = true;
                appliedUserCoupon.UsedAt = DateTime.Now;

                appliedCoupon.Quantity -= 1;
                if (appliedCoupon.Quantity <= 0)
                {
                    appliedCoupon.Quantity = 0;
                    appliedCoupon.IsActive = false;
                }
            }

            _context.Carts.RemoveRange(selectedCartItems);

            await _context.SaveChangesAsync();

            var savedOrder = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderId == order.OrderId);

            if (savedOrder != null)
            {
                try
                {
                    var customerBody = await _viewRender.RenderToStringAsync(
                        this,
                        "~/Views/Email/CustomerOrderConfirmation.cshtml",
                        savedOrder
                    );

                    await _emailService.SendEmail(
                        savedOrder.Email,
                        $"[TIME STORE] Xác nhận đơn hàng #{savedOrder.OrderCode}",
                        customerBody
                    );
                }
                catch
                {
                }

                try
                {
                    var adminBody = await _viewRender.RenderToStringAsync(
                        this,
                        "~/Views/Email/AdminNewOrderNotification.cshtml",
                        savedOrder
                    );

                    await _emailService.SendAdminEmail(
                        $"[TIME STORE] Có đơn hàng mới #{savedOrder.OrderCode}",
                        adminBody
                    );
                }
                catch
                {
                }
            }

            return RedirectToAction("Success", new { id = order.OrderId });
        }

        // ===================== USER CANCEL ORDER =====================
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var order = await _context.Orders
                .Include(x => x.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(x => x.OrderId == id && x.UserId == user.Id);

            if (order == null)
                return NotFound();

            if (!CanUserCancelOrder(order))
            {
                TempData["Error"] = "Đơn hàng này không thể hủy. Bạn chỉ được hủy khi đơn đang ở trạng thái chờ xử lý.";
                return RedirectToAction("Detail", new { id = order.OrderId });
            }

            order.Status = "Đã hủy";

            if (!string.IsNullOrWhiteSpace(order.CouponCode))
            {
                var userCoupon = await _context.UserCoupons
                    .Include(x => x.Coupon)
                    .FirstOrDefaultAsync(x =>
                        x.UserId == user.Id &&
                        x.IsUsed &&
                        x.Coupon != null &&
                        x.Coupon.Code == order.CouponCode);

                if (userCoupon != null)
                {
                    userCoupon.IsUsed = false;
                    userCoupon.UsedAt = null;

                    if (userCoupon.Coupon != null)
                    {
                        userCoupon.Coupon.Quantity += 1;
                        userCoupon.Coupon.IsActive = true;
                    }
                }
            }

            await _context.SaveChangesAsync();

            try
            {
                var customerBody = await _viewRender.RenderToStringAsync(
                    this,
                    "~/Views/Email/CustomerOrderCancelled.cshtml",
                    order
                );

                await _emailService.SendEmail(
                    order.Email,
                    $"[TIME STORE] Đơn hàng #{order.OrderCode} đã được hủy",
                    customerBody
                );
            }
            catch
            {
            }

            try
            {
                var adminBody = await _viewRender.RenderToStringAsync(
                    this,
                    "~/Views/Email/AdminOrderCancelledNotification.cshtml",
                    order
                );

                await _emailService.SendAdminEmail(
                    $"[TIME STORE] Khách đã hủy đơn hàng #{order.OrderCode}",
                    adminBody
                );
            }
            catch
            {
            }

            TempData["Success"] = $"Đã hủy đơn hàng #{order.OrderCode} thành công.";
            return RedirectToAction("CancelSuccess", new { id = order.OrderId });
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> CancelSuccess(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var order = await _context.Orders
                .FirstOrDefaultAsync(x => x.OrderId == id && x.UserId == user.Id);

            if (order == null)
                return NotFound();

            return View(order);
        }

        private static bool CanUserCancelOrder(Order order)
        {
            return order.Status == "Chờ xử lý";
        }

        // ===================== AJAX SHIP =====================
        [HttpGet]
        public async Task<IActionResult> GetShippingFee(string city)
        {
            var fee = await _context.ShippingFees
                .Where(x => x.City == city)
                .Select(x => x.Fee)
                .FirstOrDefaultAsync();

            return Json(fee);
        }

        // ===================== SUCCESS =====================
        public async Task<IActionResult> Success(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var order = await _context.Orders
                .FirstOrDefaultAsync(x => x.OrderId == id && x.UserId == user.Id);

            if (order == null)
                return NotFound();

            return View(order);
        }

        private async Task LoadContactInfoToViewModel(CheckoutViewModel model)
        {
            var config = await _context.ContactInfos.FirstOrDefaultAsync();

            if (config != null)
            {
                model.AvailablePaymentMethods = config.PaymentMethod?
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList() ?? new List<string>();

                ViewBag.BankName = config.BankName;
                ViewBag.BankAccount = config.BankAccount;
            }
            else
            {
                model.AvailablePaymentMethods = new List<string>();
                ViewBag.BankName = "";
                ViewBag.BankAccount = "";
            }
        }

        private async Task<List<CouponViewModel>> GetCollectedCouponsAsync(string userId)
        {
            return await _context.UserCoupons
                .Include(x => x.Coupon)
                .Where(x => x.UserId == userId
                            && !x.IsUsed
                            && x.Coupon != null
                            && x.Coupon.IsActive)
                .OrderByDescending(x => x.CollectedAt)
                .Select(x => new CouponViewModel
                {
                    Id = x.Coupon!.Id,
                    Code = x.Coupon.Code,
                    Description = x.Coupon.Description,
                    DiscountType = x.Coupon.DiscountType,
                    DiscountAmount = x.Coupon.DiscountAmount,
                    DiscountPercent = x.Coupon.DiscountPercent,
                    QuantityTotal = x.Coupon.Quantity,
                    QuantityRemaining = x.Coupon.Quantity,
                    MinOrderValue = x.Coupon.MinOrderValue,
                    StartDate = x.Coupon.StartDate,
                    ExpiryDate = x.Coupon.ExpiryDate,
                    IsActive = x.Coupon.IsActive,
                    IsCollected = true,
                    IsUsed = x.IsUsed
                })
                .ToListAsync();
        }

        [Authorize]
        public async Task<IActionResult> History()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var orders = await _context.Orders
                .Where(x => x.UserId == user.Id)
                .OrderByDescending(x => x.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        [Authorize]
        public async Task<IActionResult> Detail(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var order = await _context.Orders
                .Include(x => x.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(x => x.OrderId == id && x.UserId == user.Id);

            if (order == null)
                return NotFound();

            return View(order);
        }

        // ===================== PRICE CALC =====================
        private decimal GetCartItemFinalUnitPrice(Cart cartItem)
        {
            var now = DateTime.Now;

            var productDiscount = cartItem.Product.Discounts?
                .Where(d => d.IsActive
                         && d.VariantId == null
                         && d.StartDate <= now
                         && d.EndDate >= now)
                .OrderByDescending(d => d.DiscountId)
                .FirstOrDefault();

            if (cartItem.Variant != null)
            {
                var variantDiscount = cartItem.Product.Discounts?
                    .Where(d => d.IsActive
                             && d.VariantId == cartItem.Variant.VariantId
                             && d.StartDate <= now
                             && d.EndDate >= now)
                    .OrderByDescending(d => d.DiscountId)
                    .FirstOrDefault();

                var appliedDiscount = variantDiscount ?? productDiscount;
                var originalPrice = cartItem.Product.Price + cartItem.Variant.Price;

                return PriceHelper.GetFinalPrice(originalPrice, appliedDiscount);
            }

            return PriceHelper.GetFinalPrice(cartItem.Product.Price, productDiscount);
        }
    }
}