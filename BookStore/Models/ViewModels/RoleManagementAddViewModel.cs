using System.ComponentModel.DataAnnotations;

namespace BookStore.Models.ViewModels
{
    public class RoleManagementAddViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập mã quyền")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên hiển thị")]
        public string DisplayName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
