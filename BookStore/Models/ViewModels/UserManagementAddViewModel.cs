using System.ComponentModel.DataAnnotations;
using BookStore.Models.Entities;

namespace BookStore.Models.ViewModels
{
    public class UserManagementAddViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string PhoneNumber { get; set; } = string.Empty;

        // Bỏ Password ở đây vì hệ thống tự động gen Random

        public List<string> SelectedRoleIds { get; set; } = new List<string>();

        // Danh sách toàn bộ Role để hiển thị lên View
        public List<Role> AllRoles { get; set; } = new List<Role>();
    }
}
