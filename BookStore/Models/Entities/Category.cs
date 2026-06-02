namespace BookStore.Models.Entities
{
    public class Category
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Description { get; set; }

        public virtual ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
    }
}
