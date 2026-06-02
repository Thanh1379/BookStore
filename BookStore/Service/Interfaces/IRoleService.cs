using BookStore.Models.Entities;
using BookStore.Models.Wrappers;

namespace BookStore.Service.Interfaces
{
    public interface IRoleService
    {
        Task<PagedResult<Role>> GetRolesPagedAsync(int pageIndex, int pageSize);
        Task<IEnumerable<Role>> GetAllRolesAsync();
        Task<bool> AddRoleAsync(Role role);
        Task<Role?> GetRoleByIdAsync(string id);
        Task<bool> UpdateRoleAsync(Role role);
    }
}
