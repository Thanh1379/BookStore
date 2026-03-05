using BookStore.Service.DTO;

namespace BookStore.Service.Interfaces
{
    public interface IBookService
    {
        Task<List<BookDTO>> GetTrendingBooksAsync();
    }
}
