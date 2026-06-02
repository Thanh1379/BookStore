using System.ComponentModel.DataAnnotations;

namespace BookStore.Models.ViewModels
{
    public class RoleManagementUpdateViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mã quyền")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên hiển thị")]
        public string DisplayName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public List<BookStore.Models.Entities.Permission> AllPermissions { get; set; } = new List<BookStore.Models.Entities.Permission>();
        public List<string> SelectedPermissionIds { get; set; } = new List<string>();
    }
}
