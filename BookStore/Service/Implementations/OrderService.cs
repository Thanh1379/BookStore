using BookStore.Data;
using BookStore.Models.Entities;
using BookStore.Models.Enum;
using BookStore.Models.ViewModels;
using BookStore.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Service.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICartService _cartService;

        public OrderService(ApplicationDbContext context, ICartService cartService)
        {
            _context = context;
            _cartService = cartService;
        }

        public async Task<string> CreateOrderAsync(CheckoutViewModel model, string? userId)
        {
            var cartItems = await _cartService.GetCartItemsAsync();
            if (!cartItems.Any())
            {
                throw new Exception("Giỏ hàng trống.");
            }

            // Tính tổng tiền dựa trên giá trong DB để tránh sai lệch từ Frontend
            decimal totalPrice = 0;
            var orderItems = new List<OrderItem>();

            foreach (var item in cartItems)
            {
                var book = await _context.Books.FindAsync(item.BookId);
                if (book != null)
                {
                    decimal price = book.NewPrice > 0 ? book.NewPrice : book.OldPrice;
                    totalPrice += price * item.Quantity;

                    orderItems.Add(new OrderItem
                    {
                        Id = Guid.NewGuid().ToString(),
                        BookId = book.Id,
                        Quantity = (ushort)item.Quantity,
                        UnitPrice = price
                    });
                }
            }

            var order = new Order
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                TotalPrice = totalPrice,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                OrderItems = orderItems
            };

            var shippingInfo = new OrderShippingInfo
            {
                Id = Guid.NewGuid().ToString(),
                OrderId = order.Id,
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Address = new OrderAddress
                {
                    Street = model.Street,
                    Ward = model.Ward,
                    District = model.District,
                    Province = model.Province,
                    Zipcode = model.Zipcode
                }
            };

            order.OrderShippingInfo = shippingInfo;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Clear giỏ hàng sau khi đặt thành công
            _cartService.ClearCart();

            return order.Id;
        }

        public async Task<List<Order>> GetCustomerOrdersAsync(string userId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Book)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order?> GetCustomerOrderDetailAsync(string orderId, string userId)
        {
            return await _context.Orders
                .Include(o => o.OrderShippingInfo)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Book)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
        }

        public async Task<bool> CancelCustomerOrderAsync(string orderId, string userId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
                
            if (order == null || order.Status != OrderStatus.Pending)
            {
                return false;
            }

            order.Status = OrderStatus.Cancelled;
            order.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
