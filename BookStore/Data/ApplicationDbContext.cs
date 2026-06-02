using BookStore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderShippingInfo> OrderShippingInfos { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<BookCategory> BookCategories { get; set; }
        public DbSet<UserDetail> UserDetails { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            modelBuilder.Entity<RolePermission>()
                .HasKey(rp => new { rp.RoleId, rp.PermissionId });

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId);

            SeedPermissions(modelBuilder);
        }

        private void SeedPermissions(ModelBuilder modelBuilder)
        {
            var permissions = new List<Permission>
            {
                new Permission { Id = "P-System-Manage", Name = "System.Manage", DisplayName = "Truy cập Quản Trị", Module = "Hệ Thống", Description = "Quyền cơ bản để truy cập vào trang Admin Dashboard" },
                // Dashboard
                new Permission { Id = "P-Dashboard-View", Name = "Dashboard.View", DisplayName = "Xem Tổng Quan", Module = "Thống Kê", Description = "Cho phép truy cập trang chủ Admin" },

                // Sách (CRUD)
                new Permission { Id = "P-Books-Create", Name = "Books.Create", DisplayName = "Thêm Sách", Module = "Quản lý Sách", Description = "Thêm sách mới" },
                new Permission { Id = "P-Books-Read", Name = "Books.Read", DisplayName = "Xem Sách", Module = "Quản lý Sách", Description = "Xem danh sách sách" },
                new Permission { Id = "P-Books-Update", Name = "Books.Update", DisplayName = "Sửa Sách", Module = "Quản lý Sách", Description = "Chỉnh sửa sách" },
                new Permission { Id = "P-Books-Delete", Name = "Books.Delete", DisplayName = "Xóa Sách", Module = "Quản lý Sách", Description = "Xóa sách khỏi hệ thống" },

                // Danh mục
                new Permission { Id = "P-Categories-Manage", Name = "Categories.Manage", DisplayName = "Quản lý Danh Mục", Module = "Quản lý Sách", Description = "Toàn quyền cấu hình danh mục" },

                // Đơn hàng (Read, Update)
                new Permission { Id = "P-Orders-Read", Name = "Orders.Read", DisplayName = "Xem Đơn Hàng", Module = "Quản lý Đơn Hàng", Description = "Xem lịch sử đơn hàng" },
                new Permission { Id = "P-Orders-Update", Name = "Orders.Update", DisplayName = "Xử Lý Đơn", Module = "Quản lý Đơn Hàng", Description = "Cập nhật trạng thái đơn hàng" },

                // Người dùng
                new Permission { Id = "P-Users-Manage", Name = "Users.Manage", DisplayName = "Quản lý Khách Hàng", Module = "Người Dùng", Description = "Xem và sửa thông tin User" },

                // Roles (Tối cao)
                new Permission { Id = "P-Roles-Manage", Name = "Roles.Manage", DisplayName = "Quản lý Phân Quyền", Module = "Hệ Thống", Description = "Tạo Role và phân quyền (Chỉ Admin)" }
            };

            modelBuilder.Entity<Permission>().HasData(permissions);

            // Cấp toàn bộ quyền cho Role Admin (Giả định Role Admin có Id = "admin-role-id" hoặc ta dùng string cứng nếu đã seed Role)
            // Vì Role được seed trong DataSeeder (không phải OnModelCreating), nên ta cần cẩn thận.
            // Nếu có thể, hãy seed một vài quyền mẫu cho Admin Role nếu biết Id.
            // Tuy nhiên, việc seed RolePermissions tốt nhất là được chạy trong Program.cs cùng lúc với DataSeeder.SeedAdminUserAsync.
        }
    }
}
