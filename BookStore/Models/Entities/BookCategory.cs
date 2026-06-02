namespace BookStore.Models.Entities
{
    public class BookCategory
    {
        public string BookId { get; set; } = string.Empty;
        public virtual Book Book { get; set; } = null!;

        public string CategoryId { get; set; } = string.Empty;
        public virtual Category Category { get; set; } = null!;
    }
}
