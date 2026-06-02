using BookStore.Models.Enum;

namespace BookStore.Models.Entities
{
    public class Order
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public virtual OrderShippingInfo? OrderShippingInfo { get; set; }
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        // Many to one relationship with User
        public string? UserId { get; set; }
        public virtual User? User { get; set; }
        // One to many relationship with OrderItem
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
