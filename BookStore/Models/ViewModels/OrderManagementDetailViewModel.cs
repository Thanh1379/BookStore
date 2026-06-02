using BookStore.Models.Entities;
using BookStore.Models.Enum;

namespace BookStore.Models.ViewModels
{
    public class OrderManagementDetailViewModel
    {
        public string Id { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? UserId { get; set; }
        public string? Username { get; set; }
        
        public OrderShippingInfo? ShippingInfo { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
