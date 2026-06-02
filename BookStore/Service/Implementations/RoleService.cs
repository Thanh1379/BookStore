using BookStore.Data;
using BookStore.Models.Entities;
using BookStore.Models.Wrappers;
using BookStore.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Service.Implementations
{
    public class RoleService : IRoleService
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public RoleService(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public async Task<PagedResult<Role>> GetRolesPagedAsync(int pageIndex, int pageSize)
        {
            IQueryable<Role> query = _applicationDbContext.Roles.AsQueryable();

            int totalCount = await query.CountAsync();

            List<Role> roles = await query
                .OrderBy(r => r.Name)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Role>(roles, totalCount, pageIndex, pageSize);
        }

        public async Task<IEnumerable<Role>> GetAllRolesAsync()
        {
            return await _applicationDbContext.Roles.OrderBy(r => r.Name).ToListAsync();
        }

        public async Task<bool> AddRoleAsync(Role role)
        {
            _applicationDbContext.Roles.Add(role);
            return await _applicationDbContext.SaveChangesAsync() > 0;
        }

        public async Task<Role?> GetRoleByIdAsync(string id)
        {
            return await _applicationDbContext.Roles.FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<bool> UpdateRoleAsync(Role role)
        {
            _applicationDbContext.Roles.Update(role);
            return await _applicationDbContext.SaveChangesAsync() > 0;
        }
    }
}
