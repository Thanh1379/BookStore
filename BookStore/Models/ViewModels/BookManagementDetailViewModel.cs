namespace BookStore.Models.ViewModels
{
    public class BookManagementDetailViewModel
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public List<string> Categories { get; set; } = new List<string>();

        public bool Trending { get; set; }

        public string CoverImage { get; set; } = string.Empty;

        public decimal OldPrice { get; set; }

        public decimal NewPrice { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
