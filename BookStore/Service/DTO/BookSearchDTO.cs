namespace BookStore.Service.DTO
{
    public class BookSearchDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> CategoryNames { get; set; } = new List<string>();
        public List<string> CategoryIds { get; set; } = new List<string>();
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public bool Trending { get; set; }
        public string CoverImage { get; set; } = string.Empty;
    }
}
