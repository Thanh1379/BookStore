using BookStore.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        public async Task<IActionResult> Index()
        {
            var cartItems = await _cartService.GetCartItemsAsync();
            return View(cartItems);
        }

        [HttpPost]
        public IActionResult Add(string bookId, int quantity = 1)
        {
            if (string.IsNullOrEmpty(bookId) || quantity <= 0)
            {
                return BadRequest("Dữ liệu không hợp lệ.");
            }

            var newCount = _cartService.AddToCart(bookId, quantity);
            return Ok(new { success = true, count = newCount, message = "Thêm vào giỏ hàng thành công!" });
        }

        [HttpPost]
        public IActionResult Update(string bookId, int quantity)
        {
            if (string.IsNullOrEmpty(bookId) || quantity < 0)
            {
                return BadRequest("Dữ liệu không hợp lệ.");
            }

            var newCount = _cartService.UpdateQuantity(bookId, quantity);
            return Ok(new { success = true, count = newCount });
        }

        [HttpPost]
        public IActionResult Remove(string bookId)
        {
            if (string.IsNullOrEmpty(bookId))
            {
                return BadRequest("Dữ liệu không hợp lệ.");
            }

            var newCount = _cartService.RemoveFromCart(bookId);
            return Ok(new { success = true, count = newCount });
        }

        [HttpGet]
        public IActionResult GetCount()
        {
            return Ok(new { count = _cartService.GetTotalItemCount() });
        }
    }
}
