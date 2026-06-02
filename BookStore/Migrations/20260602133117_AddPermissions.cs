using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookStore.Migrations
{
    /// <inheritdoc />
    public partial class AddPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Module = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PermissionId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => new { x.RoleId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Description", "DisplayName", "Module", "Name" },
                values: new object[,]
                {
                    { "P-Books-Create", "Thêm sách mới", "Thêm Sách", "Quản lý Sách", "Books.Create" },
                    { "P-Books-Delete", "Xóa sách khỏi hệ thống", "Xóa Sách", "Quản lý Sách", "Books.Delete" },
                    { "P-Books-Read", "Xem danh sách sách", "Xem Sách", "Quản lý Sách", "Books.Read" },
                    { "P-Books-Update", "Chỉnh sửa sách", "Sửa Sách", "Quản lý Sách", "Books.Update" },
                    { "P-Categories-Manage", "Toàn quyền cấu hình danh mục", "Quản lý Danh Mục", "Quản lý Sách", "Categories.Manage" },
                    { "P-Dashboard-View", "Cho phép truy cập trang chủ Admin", "Xem Tổng Quan", "Thống Kê", "Dashboard.View" },
                    { "P-Orders-Read", "Xem lịch sử đơn hàng", "Xem Đơn Hàng", "Quản lý Đơn Hàng", "Orders.Read" },
                    { "P-Orders-Update", "Cập nhật trạng thái đơn hàng", "Xử Lý Đơn", "Quản lý Đơn Hàng", "Orders.Update" },
                    { "P-Roles-Manage", "Tạo Role và phân quyền (Chỉ Admin)", "Quản lý Phân Quyền", "Hệ Thống", "Roles.Manage" },
                    { "P-Users-Manage", "Xem và sửa thông tin User", "Quản lý Khách Hàng", "Người Dùng", "Users.Manage" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "Permissions");
        }
    }
}
