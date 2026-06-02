using System.ComponentModel.DataAnnotations;

namespace BookStore.Models.Entities
{
    public class Permission
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty; // Ví dụ: "Books.Create"

        [Required]
        [MaxLength(100)]
        public string DisplayName { get; set; } = string.Empty; // Ví dụ: "Thêm Sách"

        [MaxLength(255)]
        public string Description { get; set; } = string.Empty;

        // Group để hiển thị cho đẹp trên UI (VD: "Quản lý Sách")
        [MaxLength(100)]
        public string Module { get; set; } = string.Empty;

        public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
