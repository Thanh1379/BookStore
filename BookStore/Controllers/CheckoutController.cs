using BookStore.Models.ViewModels;
using BookStore.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly IUserService _userService;

        public CheckoutController(ICartService cartService, IOrderService orderService, IUserService userService)
        {
            _cartService = cartService;
            _orderService = orderService;
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cartItems = await _cartService.GetCartItemsAsync();
            if (!cartItems.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            var model = new CheckoutViewModel
            {
                CartItems = cartItems,
                TotalPrice = cartItems.Sum(x => x.TotalPrice)
            };

            // Tự động điền thông tin nếu đã đăng nhập
            if (User.Identity?.IsAuthenticated == true)
            {
                var userProfile = await _userService.GetUserProfileAsync(User.Identity.Name!);
                if (userProfile != null)
                {
                    model.Name = userProfile.UserDetail?.FullName ?? userProfile.Username;
                    model.Email = userProfile.Email;
                    model.Phone = userProfile.PhoneNumber;
                    
                    if (!string.IsNullOrEmpty(userProfile.UserDetail?.DefaultAddress))
                    {
                        model.Street = userProfile.UserDetail.DefaultAddress;
                    }
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessCheckout(CheckoutViewModel model)
        {
            var cartItems = await _cartService.GetCartItemsAsync();
            if (!cartItems.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            if (!ModelState.IsValid)
            {
                model.CartItems = cartItems;
                model.TotalPrice = cartItems.Sum(x => x.TotalPrice);
                return View("Index", model);
            }

            try
            {
                string? userId = null;
                if (User.Identity?.IsAuthenticated == true)
                {
                    var user = await _userService.GetUserProfileAsync(User.Identity.Name!);
                    userId = user?.Id;
                }

                var orderId = await _orderService.CreateOrderAsync(model, userId);

                return RedirectToAction("Success", new { orderId = orderId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                model.CartItems = cartItems;
                model.TotalPrice = cartItems.Sum(x => x.TotalPrice);
                return View("Index", model);
            }
        }

        [HttpGet]
        public IActionResult Success(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.OrderId = orderId;
            return View();
        }
    }
}
