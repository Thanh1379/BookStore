using BookStore.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IUserService _userService;

        public OrdersController(IOrderService orderService, IUserService userService)
        {
            _orderService = orderService;
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userService.GetUserProfileAsync(User.Identity.Name!);
            if (user == null) return NotFound();

            var orders = await _orderService.GetCustomerOrdersAsync(user.Id);
            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var user = await _userService.GetUserProfileAsync(User.Identity.Name!);
            if (user == null) return NotFound();

            var order = await _orderService.GetCustomerOrderDetailAsync(id, user.Id);
            if (order == null) return NotFound();

            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var user = await _userService.GetUserProfileAsync(User.Identity.Name!);
            if (user == null) return NotFound();

            var success = await _orderService.CancelCustomerOrderAsync(id, user.Id);
            if (success)
            {
                TempData["SuccessMessage"] = "Hủy đơn hàng thành công.";
            }
            else
            {
                TempData["ErrorMessage"] = "Hủy đơn hàng thất bại. Đơn hàng không tồn tại hoặc không thể hủy vào lúc này.";
            }

            return RedirectToAction("Detail", new { id = id });
        }
    }
}
