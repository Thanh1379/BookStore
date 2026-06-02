namespace BookStore.Models.Entities
{
    public class Book
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public virtual ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();

        public bool Trending { get; set; }

        public string CoverImage { get; set; } = string.Empty;

        public decimal OldPrice { get; set; }

        public decimal NewPrice { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        // Many to many relationship with Order through OrderItem
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}