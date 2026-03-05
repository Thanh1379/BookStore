namespace BookStore.Models.ViewModels
{
    public class BookManagementAddViewModel
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public bool Trending { get; set; }

        public IFormFile? CoverImage { get; set; }

        public decimal Price { get; set; }
    }
}
