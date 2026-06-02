namespace BookStore.Models.ViewModels
{
    public class BookManagementAddViewModel
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public List<string> SelectedCategoryIds { get; set; } = new List<string>();

        public bool Trending { get; set; }

        public IFormFile? CoverImage { get; set; }

        public string? CoverImageUrl { get; set; }

        public decimal Price { get; set; }
    }
}
