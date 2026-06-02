using BookStore.Data;
using BookStore.Models.Entities;
using BookStore.Service.Interfaces;

namespace BookStore.Service.Implementations
{
    public class BookCategoryService : IBookCategoryService
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public BookCategoryService(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public async Task AddCategoriesForBookAsync(string bookId, List<string> categoryIds)
        {
            if (categoryIds == null || !categoryIds.Any()) return;

            foreach (var categoryId in categoryIds)
            {
                _applicationDbContext.BookCategories.Add(new BookCategory
                {
                    BookId = bookId,
                    CategoryId = categoryId
                });
            }
            
            await Task.CompletedTask;
        }

        public async Task UpdateCategoriesForBookAsync(string bookId, List<string> categoryIds)
        {
            // Xóa các danh mục cũ
            var existingBookCategories = _applicationDbContext.BookCategories.Where(bc => bc.BookId == bookId);
            _applicationDbContext.BookCategories.RemoveRange(existingBookCategories);

            // Thêm các danh mục mới
            await AddCategoriesForBookAsync(bookId, categoryIds);
        }
    }
}
