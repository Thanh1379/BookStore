namespace BookStore.Models.Entities
{
    public class OrderShippingInfo
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string OrderId { get; set; } = string.Empty;
        public virtual Order Order { get; set; } = null!;
        
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public OrderAddress Address { get; set; } = new();
    }
}
