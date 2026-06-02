using BookStore.Service.DTO;

namespace BookStore.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<BookDTO> TrendingProducts { get; set; } = new List<BookDTO>();
        public Dictionary<string, List<BookDTO>> CategoryBooks { get; set; } = new Dictionary<string, List<BookDTO>>();
    }
}
