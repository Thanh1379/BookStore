using BookStore.Models.Entities;
using BookStore.Models.Wrappers;

namespace BookStore.Service.Interfaces
{
    public interface ICategoryService
    {
        Task<PagedResult<Category>> GetCategoriesPagedAsync(int pageIndex, int pageSize);
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<bool> AddCategoryAsync(Category category);
        Task<Category?> GetCategoryByIdAsync(string id);
        Task<Category?> GetCategoryByNameAsync(string name);
        Task<bool> UpdateCategoryAsync(Category category);
    }
}
