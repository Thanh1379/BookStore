using BookStore.Models.Entities;
using BookStore.Models.Enum;
using BookStore.Models.Wrappers;
using BookStore.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Service.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly IUserService _userService;
        private readonly IBookService _bookService;
        private readonly IRoleService _roleService;
        private readonly ICategoryService _categoryService;
        private readonly BookStore.Data.ApplicationDbContext _context;

        public AdminService(
            IUserService userService, 
            IBookService bookService, 
            IRoleService roleService, 
            ICategoryService categoryService,
            BookStore.Data.ApplicationDbContext context)
        {
            _userService = userService;
            _bookService = bookService;
            _roleService = roleService;
            _categoryService = categoryService;
            _context = context;
        }

        public async Task<BookStore.Models.ViewModels.AdminDashboardViewModel> GetDashboardStatsAsync()
        {
            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);

            var totalUsers = await _context.Users.CountAsync();
            var totalBooks = await _context.Books.CountAsync();
            var pendingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Pending);

            var monthlyRevenue = await _context.Orders
                .Where(o => o.CreatedAt >= startOfMonth && o.Status != OrderStatus.Cancelled)
                .SumAsync(o => (decimal?)o.TotalPrice) ?? 0m;

            var recentOrders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .Take(5)
                .ToListAsync();

            return new BookStore.Models.ViewModels.AdminDashboardViewModel
            {
                TotalUsers = totalUsers,
                TotalBooks = totalBooks,
                PendingOrders = pendingOrders,
                MonthlyRevenue = monthlyRevenue,
                RecentOrders = recentOrders
            };
        }

        public async Task<PagedResult<User>> GetUsersPagedAsync(int pageIndex, int pageSize)
        {
            return await _userService.GetUsersPagedAsync(pageIndex, pageSize);
        }

        public async Task<User?> GetUserByIdAsync(string id)
        {
            return await _userService.GetUserByIdAsync(id);
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            return await _userService.UpdateUserAsync(user);
        }

        public async Task<BookStore.Models.Common.ServiceResult> AddUserAdminAsync(User user, string plainPassword, List<string> roleIds)
        {
            // Kiểm tra trùng lặp email
            var existUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
            if (existUser != null)
            {
                return BookStore.Models.Common.ServiceResult.Failure("Email này đã được sử dụng trong hệ thống.");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(plainPassword);
            user.CreatedAt = DateTime.UtcNow;
            user.IsActive = true; // Kích hoạt luôn

            // Khởi tạo UserDetail rỗng
            user.UserDetail = new UserDetail
            {
                UserId = user.Id,
                FullName = "", // Mặc định rỗng, admin có thể không điền hoặc update sau
                UpdatedAt = DateTime.UtcNow
            };

            // Map Roles
            if (roleIds != null && roleIds.Any())
            {
                foreach (var roleId in roleIds)
                {
                    var role = await _context.Roles.FindAsync(roleId);
                    if (role != null)
                    {
                        user.UserRoles.Add(new UserRole { RoleId = role.Id, User = user });
                    }
                }
            }
            else 
            {
                // Nếu không chọn role nào, gán mặc định Role "User"
                var defaultRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "User");
                if (defaultRole != null)
                {
                    user.UserRoles.Add(new UserRole { RoleId = defaultRole.Id, User = user });
                }
            }

            _context.Users.Add(user);
            try
            {
                await _context.SaveChangesAsync();
                return BookStore.Models.Common.ServiceResult.Success();
            }
            catch (Exception ex)
            {
                return BookStore.Models.Common.ServiceResult.Failure("Đã xảy ra lỗi khi tạo người dùng: " + ex.Message);
            }
        }

        public async Task<PagedResult<Order>> GetOrdersPagedAsync(int pageIndex, int pageSize, OrderStatus? statusFilter = null)
        {
            var query = _context.Orders
                .Include(o => o.OrderShippingInfo)
                .AsQueryable();

            if (statusFilter.HasValue)
            {
                query = query.Where(o => o.Status == statusFilter.Value);
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Order>(items, totalCount, pageIndex, pageSize);
        }

        public async Task<Order?> GetOrderByIdAsync(string id)
        {
            return await _context.Orders
                .Include(o => o.OrderShippingInfo)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Book)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<bool> UpdateOrderStatusAsync(string id, OrderStatus newStatus)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return false;

            order.Status = newStatus;
            order.UpdatedAt = DateTime.UtcNow;
            
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PagedResult<Book>> GetBooksPagedAsync(int pageIndex, int pageSize)
        {
            return await _bookService.GetBooksPagedAsync(pageIndex, pageSize);
        }

        public async Task<PagedResult<Book>> SearchBooksAdminAsync(string keyword, int pageIndex, int pageSize)
        {
            var searchResult = await _bookService.SearchBooksAsync(keyword, pageIndex, pageSize);

            var books = new List<Book>();
            foreach (var dto in searchResult.Items)
            {
                var book = await _bookService.GetBookByIdAsync(dto.Id);
                if (book != null)
                {
                    books.Add(book);
                }
            }

            return new PagedResult<Book>(books, searchResult.TotalCount, pageIndex, pageSize);
        }

        public async Task<bool> AddBookAsync(Book book, List<string> categoryIds)
        {
            return await _bookService.AddBookAsync(book, categoryIds);
        }

        public async Task<Book?> GetBookByIdAsync(string id)
        {
            return await _bookService.GetBookByIdAsync(id);
        }

        public async Task<bool> UpdateBookAsync(Book book, List<string> categoryIds)
        {
            return await _bookService.UpdateBookAsync(book, categoryIds);
        }

        public async Task<bool> DeleteBookAsync(string id)
        {
            return await _bookService.DeleteBookAsync(id);
        }

        public async Task<int> UploadBooksFromCsvAsync(IFormFile file)
        {
            return await _bookService.UploadBooksFromCsvAsync(file);
        }

        public async Task<int> SyncAllBooksToElasticSearchAsync()
        {
            return await _bookService.SyncAllBooksToElasticSearchAsync();
        }

        public async Task<PagedResult<Role>> GetRolesPagedAsync(int pageIndex, int pageSize)
        {
            return await _roleService.GetRolesPagedAsync(pageIndex, pageSize);
        }

        public async Task<IEnumerable<Role>> GetAllRolesAsync()
        {
            return await _roleService.GetAllRolesAsync();
        }

        public async Task<bool> AddRoleAsync(Role role)
        {
            return await _roleService.AddRoleAsync(role);
        }

        public async Task<Role?> GetRoleByIdAsync(string id)
        {
            return await _context.Roles
                .Include(r => r.RolePermissions)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<bool> UpdateRoleAsync(Role role, List<string> permissionIds)
        {
            var existingRole = await _context.Roles
                .Include(r => r.RolePermissions)
                .FirstOrDefaultAsync(r => r.Id == role.Id);

            if (existingRole == null) return false;

            existingRole.Name = role.Name;
            existingRole.DisplayName = role.DisplayName;
            existingRole.Description = role.Description;

            existingRole.RolePermissions.Clear();

            if (permissionIds != null)
            {
                foreach (var permId in permissionIds)
                {
                    existingRole.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = permId });
                }
            }

            _context.Roles.Update(existingRole);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Permission>> GetAllPermissionsAsync()
        {
            return await _context.Permissions.OrderBy(p => p.Module).ToListAsync();
        }

        public async Task<PagedResult<Category>> GetCategoriesPagedAsync(int pageIndex, int pageSize)
        {
            return await _categoryService.GetCategoriesPagedAsync(pageIndex, pageSize);
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _categoryService.GetAllCategoriesAsync();
        }

        public async Task<bool> AddCategoryAsync(Category category)
        {
            return await _categoryService.AddCategoryAsync(category);
        }

        public async Task<Category?> GetCategoryByIdAsync(string id)
        {
            return await _categoryService.GetCategoryByIdAsync(id);
        }

        public async Task<Category?> GetCategoryByNameAsync(string name)
        {
            return await _categoryService.GetCategoryByNameAsync(name);
        }

        public async Task<bool> UpdateCategoryAsync(Category category)
        {
            return await _categoryService.UpdateCategoryAsync(category);
        }
    }
}
