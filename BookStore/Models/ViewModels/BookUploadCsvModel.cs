namespace BookStore.Models.ViewModels
{
    public class BookUploadCsvModel
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public bool Trending { get; set; }
    }
}
