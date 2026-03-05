using BookStore.Models.Entities;
using BookStore.Models.Wrappers;

namespace BookStore.Service.Interfaces
{
    public interface IAdminService
    {
        Task<PagedResult<User>> GetUsersPagedAsync(int pageIndex, int pageSize);
        Task<PagedResult<Book>> GetBooksPagedAsync(int pageIndex, int pageSize);
        void AddBookAsync(Book book);
        Task<Book?> GetBookByIdAsync(string id);
        Task<bool> UpdateBookAsync(Book book);
        Task<bool> DeleteBookAsync(string id);
    }
}
