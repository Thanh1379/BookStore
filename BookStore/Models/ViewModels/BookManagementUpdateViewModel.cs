namespace BookStore.Models.ViewModels
{
    public class BookManagementUpdateViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public bool Trending { get; set; }

        public string CoverImage { get; set; } = string.Empty;
        public IFormFile? CoverImageUpdate { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
