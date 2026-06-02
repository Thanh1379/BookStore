using System.ComponentModel.DataAnnotations;
using BookStore.Models.Entities;

namespace BookStore.Models.ViewModels
{
    public class UserManagementUpdateViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên người dùng")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public List<string> SelectedRoleIds { get; set; } = new List<string>();

        public List<Role> AvailableRoles { get; set; } = new List<Role>();
    }
}
