using BookStore.Models.Entities;
using BookStore.Models.Enum;
using BookStore.Models.Wrappers;

namespace BookStore.Service.Interfaces
{
    public interface IAdminService
    {
        Task<BookStore.Models.ViewModels.AdminDashboardViewModel> GetDashboardStatsAsync();
        
        Task<PagedResult<User>> GetUsersPagedAsync(int pageIndex, int pageSize);
        Task<User?> GetUserByIdAsync(string id);
        Task<bool> UpdateUserAsync(User user);
        Task<BookStore.Models.Common.ServiceResult> AddUserAdminAsync(User user, string plainPassword, List<string> roleIds);

        Task<PagedResult<Order>> GetOrdersPagedAsync(int pageIndex, int pageSize, OrderStatus? statusFilter = null);
        Task<Order?> GetOrderByIdAsync(string id);
        Task<bool> UpdateOrderStatusAsync(string id, OrderStatus newStatus);

        Task<PagedResult<Book>> GetBooksPagedAsync(int pageIndex, int pageSize);
        Task<PagedResult<Book>> SearchBooksAdminAsync(string keyword, int pageIndex, int pageSize);
        Task<bool> AddBookAsync(Book book, List<string> categoryIds);
        Task<Book?> GetBookByIdAsync(string id);
        Task<bool> UpdateBookAsync(Book book, List<string> categoryIds);
        Task<bool> DeleteBookAsync(string id);
        Task<int> UploadBooksFromCsvAsync(IFormFile file);
        Task<int> SyncAllBooksToElasticSearchAsync();

        Task<PagedResult<Role>> GetRolesPagedAsync(int pageIndex, int pageSize);
        Task<IEnumerable<Role>> GetAllRolesAsync();
        Task<bool> AddRoleAsync(Role role);
        Task<Role?> GetRoleByIdAsync(string id);
        Task<bool> UpdateRoleAsync(Role role, List<string> permissionIds);
        Task<IEnumerable<Permission>> GetAllPermissionsAsync();

        Task<PagedResult<Category>> GetCategoriesPagedAsync(int pageIndex, int pageSize);
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<bool> AddCategoryAsync(Category category);
        Task<Category?> GetCategoryByIdAsync(string id);
        Task<Category?> GetCategoryByNameAsync(string name);
        Task<bool> UpdateCategoryAsync(Category category);
    }
}
