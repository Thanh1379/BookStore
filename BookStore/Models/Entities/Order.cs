namespace BookStore.Models.Entities
{
    public class Order
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public OrderAddress Address { get; set; } = new();
        public string Phone { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        // Many to one relationship with User
        public string? UserId { get; set; }
        public virtual User? User { get; set; }
        // One to many relationship with OrderItem
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
