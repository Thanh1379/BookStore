using BookStore.Data;
using BookStore.Models.Entities;
using BookStore.Models.Wrappers;
using BookStore.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Service.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _applicationDbContext;
        public AdminService(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public async Task<PagedResult<User>> GetUsersPagedAsync(int pageIndex, int pageSize)
        {
            IQueryable<User> query = _applicationDbContext.Users.AsQueryable();

            int totalCount = await query.CountAsync();

            List<User> users = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<User>(users, totalCount, pageIndex, pageSize);
        }

        public async Task<PagedResult<Book>> GetBooksPagedAsync(int pageIndex, int pageSize)
        {
            IQueryable<Book> query = _applicationDbContext.Books.AsQueryable();

            int totalCount = await query.CountAsync();

            List<Book> books = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Book>(books, totalCount, pageIndex, pageSize);
        }

        public void AddBookAsync(Book book)
        {
            _applicationDbContext.Books.Add(book);
            _applicationDbContext.SaveChangesAsync();
        }

        public async Task<Book?> GetBookByIdAsync(string id)
        {
            Book? book = await _applicationDbContext.Books.FirstOrDefaultAsync(b => b.Id == id);
            return book;
        }

        public async Task<bool> UpdateBookAsync(Book book)
        {
            _applicationDbContext.Books.Update(book);
            return await _applicationDbContext.SaveChangesAsync() > 0;
        }
        public async Task<bool> DeleteBookAsync(string id)
        {
            Book? book = await _applicationDbContext.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book == null)
            {
                return false;
            }
            _applicationDbContext.Books.Remove(book);
            return await _applicationDbContext.SaveChangesAsync() > 0;
        }

    }
}
