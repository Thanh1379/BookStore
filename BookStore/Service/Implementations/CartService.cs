using BookStore.Data;
using BookStore.Models.ViewModels;
using BookStore.Service.DTO;
using BookStore.Service.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace BookStore.Service.Implementations
{
    public class CartService : ICartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationDbContext _context;
        private const string CartCookieName = "ShoppingCart";

        public CartService(IHttpContextAccessor httpContextAccessor, ApplicationDbContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        private List<CartItemCookieDTO> GetCartCookie()
        {
            var cookie = _httpContextAccessor.HttpContext?.Request.Cookies[CartCookieName];
            if (string.IsNullOrEmpty(cookie))
            {
                return new List<CartItemCookieDTO>();
            }

            try
            {
                var cart = JsonSerializer.Deserialize<List<CartItemCookieDTO>>(cookie);
                return cart ?? new List<CartItemCookieDTO>();
            }
            catch
            {
                return new List<CartItemCookieDTO>();
            }
        }

        private void SaveCartCookie(List<CartItemCookieDTO> cart)
        {
            var options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(30),
                HttpOnly = false, // Allow JS to read if needed, or keep false to let JS clear it
                IsEssential = true,
                Secure = true,
                SameSite = SameSiteMode.Lax
            };

            var json = JsonSerializer.Serialize(cart);
            _httpContextAccessor.HttpContext?.Response.Cookies.Append(CartCookieName, json, options);
        }

        public async Task<List<CartItemViewModel>> GetCartItemsAsync()
        {
            var cookieItems = GetCartCookie();
            if (!cookieItems.Any())
            {
                return new List<CartItemViewModel>();
            }

            var bookIds = cookieItems.Select(c => c.BookId).ToList();
            var books = await _context.Books
                .Where(b => bookIds.Contains(b.Id))
                .Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.CoverImage,
                    b.NewPrice
                })
                .ToListAsync();

            var result = new List<CartItemViewModel>();
            foreach (var item in cookieItems)
            {
                var book = books.FirstOrDefault(b => b.Id == item.BookId);
                if (book != null)
                {
                    result.Add(new CartItemViewModel
                    {
                        BookId = book.Id,
                        Title = book.Title,
                        CoverImage = book.CoverImage ?? string.Empty,
                        Price = book.NewPrice,
                        Quantity = item.Quantity
                    });
                }
            }

            return result;
        }

        public int AddToCart(string bookId, int quantity)
        {
            var cart = GetCartCookie();
            var existingItem = cart.FirstOrDefault(c => c.BookId == bookId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItemCookieDTO { BookId = bookId, Quantity = quantity });
            }

            SaveCartCookie(cart);
            return cart.Sum(c => c.Quantity);
        }

        public int UpdateQuantity(string bookId, int quantity)
        {
            var cart = GetCartCookie();
            var existingItem = cart.FirstOrDefault(c => c.BookId == bookId);

            if (existingItem != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(existingItem);
                }
                else
                {
                    existingItem.Quantity = quantity;
                }
                SaveCartCookie(cart);
            }
            return cart.Sum(c => c.Quantity);
        }

        public int RemoveFromCart(string bookId)
        {
            var cart = GetCartCookie();
            var existingItem = cart.FirstOrDefault(c => c.BookId == bookId);

            if (existingItem != null)
            {
                cart.Remove(existingItem);
                SaveCartCookie(cart);
            }
            return cart.Sum(c => c.Quantity);
        }

        public void ClearCart()
        {
            _httpContextAccessor.HttpContext?.Response.Cookies.Delete(CartCookieName);
        }

        public int GetTotalItemCount()
        {
            var cart = GetCartCookie();
            return cart.Sum(c => c.Quantity);
        }
    }
}
