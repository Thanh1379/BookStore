namespace BookStore.Models.Entities
{
    public class OrderItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? OrderId { get; set; }
        public virtual Order? Order { get; set; }
        public string? BookId { get; set; }
        public virtual Book? Book { get; set; }
        public ushort Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
