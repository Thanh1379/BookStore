using BookStore.Models.Entities;
using BookStore.Models.Wrappers;
using BookStore.Service.DTO;
using Microsoft.AspNetCore.Http;

namespace BookStore.Service.Interfaces
{
    public interface IBookService
    {
        Task<List<BookDTO>> GetTrendingBooksAsync();
        Task<Dictionary<string, List<BookDTO>>> GetBooksByTopCategoriesAsync(int categoryCount = 10, int booksPerCategory = 10);
        Task<PagedResult<BookDTO>> GetPublicBooksPagedAsync(int pageIndex, int pageSize, string? categoryId = null);
        Task<PagedResult<Book>> GetBooksPagedAsync(int pageIndex, int pageSize);
        Task<bool> AddBookAsync(Book book, List<string> categoryIds);
        Task<Book?> GetBookByIdAsync(string id);
        Task<List<BookDTO>> GetRelatedBooksAsync(string currentBookId, int top = 5);
        Task<bool> UpdateBookAsync(Book book, List<string> categoryIds);
        Task<bool> DeleteBookAsync(string id);
        Task<int> UploadBooksFromCsvAsync(IFormFile file);
        Task<int> SyncAllBooksToElasticSearchAsync();
        Task<PagedResult<BookSearchDTO>> SearchBooksAsync(string keyword, int pageIndex, int pageSize);
    }
}
