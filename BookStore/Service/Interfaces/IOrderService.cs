using BookStore.Models.ViewModels;

namespace BookStore.Service.Interfaces
{
    public interface IOrderService
    {
        Task<string> CreateOrderAsync(CheckoutViewModel model, string? userId);
        Task<List<BookStore.Models.Entities.Order>> GetCustomerOrdersAsync(string userId);
        Task<BookStore.Models.Entities.Order?> GetCustomerOrderDetailAsync(string orderId, string userId);
        Task<bool> CancelCustomerOrderAsync(string orderId, string userId);
    }
}
