using BookStore.Data;
using BookStore.Models.Entities;
using BookStore.Service.DTO;
using BookStore.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Service.Implementations
{
    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _context;
        public BookService (ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<BookDTO>> GetTrendingBooksAsync()
        {
            IQueryable<Book> bookQuery = _context.Books.AsQueryable();
            List<BookDTO> books = await bookQuery.Where(b => b.Trending).Select(b => new BookDTO
            {
                Id = b.Id,
                Title = b.Title,
                Description = b.Description,
                Category = b.Category,
                CoverImage = b.CoverImage,
                OldPrice = b.OldPrice,
                NewPrice = b.NewPrice
            }).ToListAsync();
            return books;
        }
    }
}
