using BookStore.Data;
using BookStore.Models.Entities;
using BookStore.Models.Wrappers;
using BookStore.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Service.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public CategoryService(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public async Task<PagedResult<Category>> GetCategoriesPagedAsync(int pageIndex, int pageSize)
        {
            IQueryable<Category> query = _applicationDbContext.Categories.AsQueryable();

            int totalCount = await query.CountAsync();

            List<Category> categories = await query
                .OrderBy(c => c.Name)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Category>(categories, totalCount, pageIndex, pageSize);
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _applicationDbContext.Categories.OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<bool> AddCategoryAsync(Category category)
        {
            _applicationDbContext.Categories.Add(category);
            return await _applicationDbContext.SaveChangesAsync() > 0;
        }

        public async Task<Category?> GetCategoryByIdAsync(string id)
        {
            return await _applicationDbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Category?> GetCategoryByNameAsync(string name)
        {
            return await _applicationDbContext.Categories.FirstOrDefaultAsync(c => c.Name == name);
        }

        public async Task<bool> UpdateCategoryAsync(Category category)
        {
            _applicationDbContext.Categories.Update(category);
            return await _applicationDbContext.SaveChangesAsync() > 0;
        }
    }
}
